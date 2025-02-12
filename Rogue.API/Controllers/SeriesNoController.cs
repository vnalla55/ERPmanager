using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class SeriesNoController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<SeriesNoController> _logger;
        private readonly ISeriesNoRepo _seriesNoRepo;
        private readonly IClaimsHelper _claimsHelper;

        public SeriesNoController(ILogger<SeriesNoController> logger, ISeriesNoRepo seriesNoRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _seriesNoRepo = seriesNoRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Update Series No
        /// <summary>
        /// Updates the series numbers for purchase orders, customer invoices, and expense references.
        /// </summary>
        /// <param name="request">The request containing the series numbers to be updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the update is successful.
        /// - A 400 status code if the input values are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("UpdateSeriesNo")]
        public IActionResult UpdateSeriesNo([FromBody] SeriesNoViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || CommonMethods.ExtractNumbers(request.PurchaseOrderNo) <= 0 || CommonMethods.ExtractNumbers(request.CustomerInvoiceNo) <= 0 || CommonMethods.ExtractNumbers(request.ExpanseReferenceNo) <= 0 || CommonMethods.ExtractNumbers(request.JobTicketNo) <= 0 || CommonMethods.ExtractNumbers(request.BillNo) <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _seriesNoRepo.UpdateSeriesNo(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"SeriesNoController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetSeriesNo
        /// <summary>
        /// Retrieves the current series numbers for purchase orders, customer invoices, and expense references.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the series numbers if retrieval is successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetSeriesNo")]
        public IActionResult GetSeriesNo()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _seriesNoRepo.GetSeriesNo();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"SeriesNoController GetSeriesNo - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
