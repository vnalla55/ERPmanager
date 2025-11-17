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
    public class TicketCategoryMappingController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<TicketCategoryMappingController> _logger;
        private readonly IPriceSheetMasterRepo _priceSheetRepo;
        private readonly IClaimsHelper _claimsHelper;

        public TicketCategoryMappingController(ILogger<TicketCategoryMappingController> logger, IPriceSheetMasterRepo priceSheetRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _priceSheetRepo = priceSheetRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Get PriceSheets
        /// <summary>
        /// Retrieves list of price sheets based on the search criteria provided in the request.
        /// </summary>
        /// <param name="request">The search criteria for retrieving price sheets.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of price sheets if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetPriceSheets")]
        public IActionResult GetPriceSheets([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _priceSheetRepo.GetPriceSheets(request);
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

                _logger.LogError($"TicketCategoryMappingController GetPriceSheets - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a price sheet based on the provided PriceSheetMasterViewModel.
        /// </summary>
        /// <param name="request">The PriceSheetMasterViewModel containing price sheet details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if successful.
        /// - A 400 status code if the input values are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] PriceSheetMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.CategoryIds.Count <= 0 || request.JobTicketCategoryId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                //if (request.Id != Guid.Empty)
                //{
                //    request.UpdatedBy = Guid.Parse(userId);
                //    request.UpdatedDate = DateTime.UtcNow;
                //}
                //else
                //{
                request.CreatedBy = Guid.Parse(userId);
                request.CreatedDate = DateTime.UtcNow;
                //}
                response = _priceSheetRepo.SavePriceSheet(request);

            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TicketCategoryMappingController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a price sheet based on the provided ID for editing.
        /// </summary>
        /// <param name="id">The unique identifier for the price sheet.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with price sheet details if successful.
        /// - A 400 status code if the provided ID is empty.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id < 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _priceSheetRepo.GetPriceSheet(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TicketCategoryMappingController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a price sheet based on the provided ID.
        /// </summary>
        /// <param name="id">The unique identifier for the price sheet to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if deletion is successful.
        /// - A 400 status code if the provided ID is empty.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(long id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _priceSheetRepo.DeletePriceSheet(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TicketCategoryMappingController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// This is use for grid column item category dropdown filter.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the addition is successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _priceSheetRepo.Add();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TicketCategoryMappingController Add - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ItemCategoryFilter
        /// <summary>
        /// Retrieves filtered item categories.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("ItemCategoryFilter")]
        public IActionResult ItemCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _priceSheetRepo.ItemCategoryFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TicketCategoryMappingController ItemCategoryFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region JTCategoryFilter
        /// <summary>
        /// Retrieves filtered job ticket categories.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if retrieval is successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("JTCategoryFilter")]
        public IActionResult JTCategoryFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _priceSheetRepo.JTCategoryFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TicketCategoryMappingController JTCategoryFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        [HttpGet]
        [Route("GetCategoryList")]
        public IActionResult GetCategoryList(long categoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _priceSheetRepo.GetCategoryList(categoryId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TicketCategoryMappingController JTCategoryFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Get Uncategorized Items
        /// <summary>
        /// Retrieves list of uncategorized ItemCodes (where JobTicketCategoryId is null).
        /// </summary>
        /// <param name="request">The search criteria for retrieving uncategorized items.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of uncategorized items if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetUncategorizedItems")]
        public IActionResult GetUncategorizedItems([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _priceSheetRepo.GetUncategorizedItems(request);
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

                _logger.LogError($"TicketCategoryMappingController GetUncategorizedItems - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Bulk Assign Category
        /// <summary>
        /// Bulk assigns JobTicketCategory to multiple ItemCodes.
        /// </summary>
        /// <param name="request">The BulkCategoryAssignmentViewModel containing ItemCode IDs and JobTicketCategory ID.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if successful.
        /// - A 400 status code if the input values are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("BulkAssignCategory")]
        public IActionResult BulkAssignCategory([FromBody] BulkCategoryAssignmentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ItemCodeIds == null || request.ItemCodeIds.Count <= 0 || request.JobTicketCategoryId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.UpdatedBy = Guid.Parse(userId);
                request.UpdatedDate = DateTime.UtcNow;

                response = _priceSheetRepo.BulkAssignCategory(request);

            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TicketCategoryMappingController BulkAssignCategory - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
