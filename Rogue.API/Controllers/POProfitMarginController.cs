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
    public class POProfitMarginController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<POProfitMarginController> _logger;
        private readonly IPOProfitMarginRepo _seriesNoRepo;
        private readonly IClaimsHelper _claimsHelper;

        public POProfitMarginController(ILogger<POProfitMarginController> logger, IPOProfitMarginRepo seriesNoRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _seriesNoRepo = seriesNoRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Update POProfitMargin
        /// <summary>
        /// Updates the profit margin for a purchase order (PO) based on the provided profit margin value.
        /// </summary>
        /// <param name="request">An instance of <see cref="POProfitMarginViewModel"/> containing the PO profit margin details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the update operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or the profit margin is less than or equal to zero.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the update process.
        /// </returns>
        [HttpPost]
        [Route("UpdatePOProfitMargin")]
        public IActionResult UpdatePOProfitMargin([FromBody] POProfitMarginViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.POProfitMargin <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _seriesNoRepo.UpdatePOProfitMargin(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"POProfitMarginController UpdatePOProfitMargin - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetPOProfitMargin
        /// <summary>
        /// Retrieves the current profit margin settings for purchase orders (POs).
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the current profit margin settings.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the settings.
        /// </returns>
        [HttpGet]
        [Route("GetPOProfitMarginSetting")]
        public IActionResult GetPOProfitMarginSetting()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _seriesNoRepo.GetPOProfitMarginSetting();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"POProfitMarginController GetPOProfitMarginSetting - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
