using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.API.Repository;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class AFENumberController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<AFENumberController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IAFENumberRepo _afeNumberRepo;

        public AFENumberController(ILogger<AFENumberController> logger, IAFENumberRepo afeNumberRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _afeNumberRepo = afeNumberRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllAFENumbers

        /// <summary>
        /// Get all afenumbers from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all afenumbers if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllAFENumbers")]
        public IActionResult GetAllAFENumber([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _afeNumberRepo.GetAllAFENumbers(request);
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

                _logger.LogError($"AFENumberController GetAllAFENumber - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        [HttpPost]
        [Route("GetAllClosedAFENumbers")]
        public IActionResult GetAllClosedAFENumbers([FromBody] SearchRequestModel searchRequest)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _afeNumberRepo.GetAllClosedAFENumbers(searchRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController GetAllClosedAFENumbers - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Internal Server Error";
            }

            return StatusCode(response.Code, response);
        }

        #region Save & Update

        /// <summary>
        /// Insert or update afe number in database.
        /// </summary>
        /// <param name="request"><see cref="AFENumberViewModel"/>The AccountDetailType model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update afe number message.
        /// - A 208 status code if duplicate afenumber.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] AFENumberViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null
                    || string.IsNullOrEmpty(request.AFENumberOrAFEProperty)
                    || request.CustomerId <= 0
                    || request.LeaseLocationIds == null
                    || !request.LeaseLocationIds.Any()
                    || request.LeaseLocationIds.Contains(Guid.Empty.ToString()))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var isDuplicateRecord = _afeNumberRepo.IsDuplicateCustomerIdAndAFENumber(request.CustomerId, request.AFENumberOrAFEProperty, request.AFENumberId);
                if (isDuplicateRecord)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = "Record already exists! Choose Different Customer or AFENumber.";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.AFENumberId != Guid.Empty)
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
                response = _afeNumberRepo.SaveAFENumber(request, firstName + " " + lastName);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get afenumber by perticular afe number id from database.
        /// </summary>
        /// <param name="afeNumberId">The AFENumber identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the afeNumberId is empty or null.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the AFENumber data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(string afeNumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(afeNumberId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _afeNumberRepo.GetAFENumber(afeNumberId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete afenumber by perticular afe number id from database.
        /// </summary>
        /// <param name="afeNumberId">The AFENumber identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(string afeNumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(afeNumberId))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _afeNumberRepo.DeleteAFENumber(afeNumberId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController Delete - {ex}");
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
                response = _afeNumberRepo.AllDelete(ids);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController AllDelete - {ex}");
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
                var result = _afeNumberRepo.Add();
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
                _logger.LogError($"AFENumberController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus

        /// <summary>
        /// Change afe number status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input response with bad request.
        /// - A 200 status code if the retrieval is successful, with AFE Numbers status changed  to approve or reject successfully in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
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
                var result = _afeNumberRepo.ChangeApprovedStatus(request, userId);
                response = result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetAllJTAFE

        /// <summary>
        /// This is use for grid column afenumber dropdown filter.
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with afenumber dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTAFE")]
        public IActionResult GetAllJTAFE()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _afeNumberRepo.GetAllJTAFE();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController GetAllJTAFE - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllLeaseLocsList

        /// <summary>
        /// This is use for grid column lease location dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with lease location dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllLeaseLocsList")]
        public IActionResult GetAllLeaseLocsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _afeNumberRepo.GetAllLeaseLocsList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController GetAllLeaseLocsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCustomersList

        /// <summary>
        /// This is use for grid column customers dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with customers dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllCustomersList")]
        public IActionResult GetAllCustomersList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _afeNumberRepo.GetAllCustomersList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController GetAllCustomersList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllJTOrderBy

        /// <summary>
        /// This is use for grid column OrderBy dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with OrderBy dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTOrderBy")]
        public IActionResult GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _afeNumberRepo.GetAllJTOrderBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController GetAllJTNoList - {ex}");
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
                response = _afeNumberRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController GetApproveBy - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ImportExcelSave
        /// <summary>
        /// Imports and saves a list of cutomer price from an Excel file.
        /// </summary>
        /// <param name="request">A list of <see cref="CustomerPriceSheetDetailListViewModel"/> representing the holidays to be imported and saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the import operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the import process.
        /// </returns>
        [HttpPost]
        [Route("ImportExcelSave")]
        public IActionResult ImportExcelSave([FromBody] List<AFENumberViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _afeNumberRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemCodes
        [HttpGet]
        [Route("GetItemCodeList")]
        public IActionResult GetItemCodeList(long subCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var data = _afeNumberRepo.GetActiveItemCodesWithImageCount(subCustomerId);
                response.Code = (int)HttpStatusCode.OK;
                response.Data = data;
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController GetItemCodeList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Failed to fetch item codes.";
            }
            return Ok(response);
        }
        #endregion

        [HttpPost]
        [Route("SaveManualServiceItems")]
        public IActionResult SaveManualServiceItems([FromBody] SaveManualImageRequest model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (model == null || model.AfeNumberId == Guid.Empty || model.Items == null || !model.Items.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }

                if (model.LeaseLocationId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Lease Location ID is required.";
                    return StatusCode(response.Code, response);
                }

                // Updated: pass LeaseLocationId to repo
                response = _afeNumberRepo.SaveManualServiceItems(model.AfeNumberId, model.Items, model.LeaseLocationId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController SaveManualServiceItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }

            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("minimumRequiredImages")]
        public IActionResult minimumRequiredImages([FromBody] MinimumRequiredImagesUpdateModel minimumRequiredImagesUpdateModel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool isMinimumRequiredimages = minimumRequiredImagesUpdateModel.MinimumRequiredImages;
                string AfeNumberId = minimumRequiredImagesUpdateModel.AfeNumberId;
                response = _afeNumberRepo.MinimumRequiredImages(isMinimumRequiredimages, AfeNumberId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController minimumRequiredImages - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }

            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("DeleteImageCountItem")]
        public IActionResult DeleteImageCountItem([FromBody] DeleteAfeLineItem deleteAfeLineItem)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string itemCodeId = deleteAfeLineItem.itemCodeId;
                string AfeNumberId = deleteAfeLineItem.afeNumber;
                response = _afeNumberRepo.DeleteImageCountItem(AfeNumberId, itemCodeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController DeleteImageCountItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }

            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("CloseAFENumber")]
        public IActionResult CloseAFENumber([FromQuery] Guid afeNumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _afeNumberRepo.CloseAFENumber(afeNumberId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController CloseAFENumber - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #region SubCustomerId - JobType mapping
        [HttpPost]
        [Route("GetJobTypesBySubCustomer")]
        public IActionResult GetJobTypesBySubCustomer([FromBody] long subCustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _afeNumberRepo.GetJobTypesBySubCustomer(subCustomerId);
                if (result == null || !result.Any())
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = null;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobTypesBySubCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region CustomerId - JobType mapping
        [HttpPost]
        [Route("GetJobTypesByCustomer")]
        public IActionResult GetJobTypesByCustomer([FromBody] long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _afeNumberRepo.GetJobTypesByCustomer(customerId);
                if (result == null || !result.Any())
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = null;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.OK;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"JobTicketController GetJobTypesByCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
