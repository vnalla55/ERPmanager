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
    public class TaxController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<TaxController> _logger;
        private readonly ITaxRepo _taxRepo;
        private readonly IClaimsHelper _claimsHelper;

        public TaxController(ILogger<TaxController> logger, ITaxRepo taxRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _taxRepo = taxRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllTax
        /// <summary>
        /// Retrieves all tax data based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter tax data.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if tax data is found.
        /// - A 404 status code if no tax data matches the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllTax")]
        public IActionResult GetAllTax([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _taxRepo.GetAllTax(request);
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

                _logger.LogError($"TaxController GetAllTax - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates tax data based on the provided request.
        /// </summary>
        /// <param name="request">The tax data to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the operation is successful.
        /// - A 400 status code if the input is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] TaxMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.TaxName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.TaxId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                }
                response = _taxRepo.SaveTax(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TaxController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves the details of a specific tax record by taxId.
        /// </summary>
        /// <param name="taxId">The unique identifier for the tax record to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with tax details if found.
        /// - A 400 status code if the taxId is invalid.
        /// - A 404 status code if no tax record is found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid taxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (taxId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _taxRepo.GetTax(taxId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TaxController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a specific tax record by taxId.
        /// </summary>
        /// <param name="taxId">The unique identifier for the tax record to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the deletion is successful.
        /// - A 400 status code if the taxId is invalid.
        /// - A 404 status code if the tax record is not found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid taxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (taxId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _taxRepo.DeleteTax(taxId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TaxController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region TaxNameFilter
        /// <summary>
        /// Retrieves filtered tax names.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the filtered tax names if successful.
        /// - A 404 status code if no tax names match the filter.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("TaxNameFilter")]
        public IActionResult TaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _taxRepo.TaxNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"TaxController TaxNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

    }
}
