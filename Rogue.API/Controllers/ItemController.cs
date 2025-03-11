using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System.Net;
using System;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ItemController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ItemController> _logger;
        private readonly IItemRepo _itemRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ItemController(ILogger<ItemController> logger, IItemRepo itemRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _itemRepo = itemRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllItem
        /// <summary>
        /// Retrieves a list of item based on the provided search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter item codes.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of item codes that match the search criteria.
        /// <br/>Returns <see cref="HttpStatusCode.NotFound"/> if no item codes are found.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetAllItem")]
        public IActionResult GetAllItem([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _itemRepo.GetAllItem(request);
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

                _logger.LogError($"ItemController GetAllItem - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
