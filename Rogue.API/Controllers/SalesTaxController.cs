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
    public class SalesTaxController : Controller
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<SalesTaxController> _logger;
        private readonly ISalesTaxRepo _salesTaxRepo;
        private readonly IClaimsHelper _claimsHelper;

        public SalesTaxController(ILogger<SalesTaxController> logger, ISalesTaxRepo salesTaxRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _salesTaxRepo = salesTaxRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllJobTicketTax
        /// <summary>
        /// Retrieves all sales tax records based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter sales tax records.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the sales tax data if records are found.
        /// - A 404 status code if no sales tax records match the search criteria.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllSalesTax")]
        public IActionResult GetAllSalesTax([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _salesTaxRepo.GetAllSalesTax(request);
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

                _logger.LogError($"SalesTaxController GetAllSalesTax - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Edit => GetById
        /// <summary>
        /// Retrieves the sales tax record for the specified sales tax ID.
        /// </summary>
        /// <param name="salesTaxId">The unique identifier of the sales tax record to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the sales tax data if the record is found.
        /// - A 400 status code if the sales tax ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid salesTaxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (salesTaxId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _salesTaxRepo.GetSalesTax(salesTaxId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"SalesTaxController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a sales tax record based on the provided data.
        /// </summary>
        /// <param name="request">The sales tax data to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the sales tax record is successfully saved or updated.
        /// - A 400 status code if the request data is invalid (e.g., missing sales tax name).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] SalesTaxViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.SalesTaxName == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.SalesTaxId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _salesTaxRepo.SaveSalesTax(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"SalesTaxController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete
        /// <summary>
        /// Deletes a sales tax record based on the provided sales tax ID.
        /// </summary>
        /// <param name="salesTaxId">The ID of the sales tax record to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the sales tax record is successfully deleted.
        /// - A 400 status code if the provided ID is invalid (e.g., empty GUID).
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid salesTaxId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (salesTaxId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _salesTaxRepo.DeleteSalesTax(salesTaxId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"SalesTaxController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region SalesTaxNameFilter
        /// <summary>
        /// Retrieves a list of sales tax names for filtering purposes.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the sales tax names are successfully retrieved.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("SalesTaxNameFilter")]
        public IActionResult SalesTaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _salesTaxRepo.SalesTaxNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"SalesTaxController SalesTaxNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
