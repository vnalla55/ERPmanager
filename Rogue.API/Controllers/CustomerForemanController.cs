using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    public class CustomerForemanController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<CustomerForemanController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly ICustomerForemanRepo _customerForemanRepo;

        public CustomerForemanController(ILogger<CustomerForemanController> logger, ICustomerForemanRepo customerForemanRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _customerForemanRepo = customerForemanRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllCustomerForeman

        /// <summary>
        /// Get all customer foreman  from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all customer foreman if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllCustomerForeman")]
        public IActionResult GetAllCustomerForeman([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _customerForemanRepo.GetAllCustomerForeman(request);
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

                _logger.LogError($"CustomerForemanController GetAllCustomerForeman - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update customer foreman in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerForemanViewModel"/>The CustomerForeman model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 208 status code if customer foreman already exist. 
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update customer foreman message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] CustomerForemanViewModel request)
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
                if (!string.IsNullOrEmpty(request.Phone) && !request.Phone.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _customerForemanRepo.IsDuplicateCustomerForeman(request.FirstName, request.LastName, request.CustomerForemanId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Customer Foreman {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.CustomerForemanId != Guid.Empty)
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
                response = _customerForemanRepo.SaveCustomerForeman(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForemanController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get customer foreman by perticular customer foreman id from database.
        /// </summary>
        /// <param name="customerForemanId">The CustomerForeman identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 404 status code if the customerForemanId is wrong.
        /// - A 200 status code if the retrieval is successful, with the customer foreman data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string customerForemanId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(customerForemanId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerForemanRepo.GetCustomerForeman(customerForemanId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForemanController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete customer foreman by perticular customer foreman id from database.
        /// </summary>
        /// <param name="customerForemanId">The CustomerForeman identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the customerForemanId is empty or no value.
        /// - A 404 status code if the ID is wrong.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string customerForemanId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(customerForemanId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerForemanRepo.DeleteCustomerForeman(customerForemanId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForemanController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("AllDelete")]
        public IActionResult AllDelete([FromBody] List<Guid> ids)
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
                response = _customerForemanRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForemanController AllDelete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _customerForemanRepo.Add();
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
                _logger.LogError($"CustomerForemanController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get Customer Representative List

        /// <summary>
        /// Get customer representative list base on customer
        /// </summary>
        /// <param name="CustomerId">The Customer identifier.</param>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with customer representative dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerRepresentativeList")]
        public IActionResult GetCustomerRepresentativeList(long CustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerForemanRepo.GetCustomerRepresentativeList(CustomerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForemanController GetCustomerRepresentativeList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetMultipleCustomersRepresentativeList

        /// <summary>
        /// Get customer representative list base on multiple customer
        /// </summary>
        /// <param name="customerIds">The Customer identifier.</param>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with customer representative dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetMultipleCustomersRepresentativeList")]
        public IActionResult GetMultipleCustomersRepresentativeList(string customerIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(customerIds))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerForemanRepo.GetMultipleCustomersRepresentativeList(customerIds);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForemanController GetMultipleCustomerRepresentativeList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// This is use for grid column customer dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with customer dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("CustomerFilter")]
        public IActionResult CustomerFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customerForemanRepo.CustomerFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForemanController CustomerFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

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
                response = _customerForemanRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ItemCategoryController GetApproveBy - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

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
                response = _customerForemanRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("ImportExcelSave")]
        public async Task<IActionResult> ImportExcelSave([FromBody] List<CustomerForemanExcelViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = await _customerForemanRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Fill County
        /// <summary>
        /// Retrieves a list of counties based on the provided state ID.
        /// </summary>
        /// <param name="stateId">The ID of the state for which counties are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the request.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the state ID is invalid (i.e., less than or equal to zero).
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the list of counties for the given state ID.
        /// </returns>
        [HttpGet]
        [Route("FillCustBranch")]
        public IActionResult FillCustBranch(long custId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (custId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _customerForemanRepo.FillCustBranch(custId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForManController FillCustBranch - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        [HttpGet]
        [Route("GetSubCustomers")]
        public IActionResult GetSubCustomers(long parentCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (parentCustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Invalid ParentCustomerId";
                    response.Data = new List<SelectListItem>();
                    return StatusCode(response.Code, response);
                }

                response = _customerForemanRepo.GetSubCustomersByParentId(parentCustomerId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanController GetSubCustomers - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to fetch sub-customers.";
                response.Data = new List<SelectListItem>();
            }

            return StatusCode(response.Code, response);
        }
    }
}
