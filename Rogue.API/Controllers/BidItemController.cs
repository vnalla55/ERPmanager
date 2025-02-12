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
    public class BidItemController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<BidItemController> _logger;
        private readonly IBidItemRepo _bidItemRepo;
        private readonly IClaimsHelper _claimsHelper;

        public BidItemController(ILogger<BidItemController> logger, IBidItemRepo bidItemRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _bidItemRepo = bidItemRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllBidItem

        /// <summary>
        /// Get all bid item from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all bid item if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllBidItem")]
        public IActionResult GetAllBidItem([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _bidItemRepo.GetAllBidItem(request);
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

                _logger.LogError($"BidItemController GetAllBidClass - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update bid item in database.
        /// </summary>
        /// <param name="request"><see cref="BidItemViewModel"/>The BidItem model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update bid item message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] BidItemViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.BidItemName) || request.BidClassId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.BidItemId != Guid.Empty)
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
                response = _bidItemRepo.SaveBidItem(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BidItemController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get bid item by perticular bid item id from database.
        /// </summary>
        /// <param name="bidItemId">The BidItem identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the retrieval is successful, with the bid item data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid bidItemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (bidItemId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _bidItemRepo.GetBidItem(bidItemId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BidItemController Edit - {ex}");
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
                var result = _bidItemRepo.Add();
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
                _logger.LogError($"BidItemController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillBidItemsByBidClassId

        /// <summary>
        /// Get all bid item based on bid class id from database.
        /// </summary>
        /// <param name="bidClassId">The BidClass identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 200 status code if the retrieval is successful, with bid item dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("FillBidItemsByBidClassId")]
        public IActionResult FillBidItemsByBidClassId(Guid bidClassId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (bidClassId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _bidItemRepo.FillBidItemsByBidClassId(bidClassId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BidItemController GetBidItemsByBidClassId - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        /// <summary>
        /// Delete bid item by perticular bid item id from database.
        /// </summary>
        /// <param name="bidItemId">The BidItem identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with bid item dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid bidItemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (bidItemId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _bidItemRepo.DeleteBidItem(bidItemId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BidItemController Delete - {ex}");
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
                response = _bidItemRepo.GetApproveBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"BidItemController GetApproveBy - {ex}");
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
                response = _bidItemRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"BidItemController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
