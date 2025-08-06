using System.Net;
using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class PhotoLibraryController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PhotoLibraryController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IPhotoLibraryRepo _photoLibraryRepo;


        public PhotoLibraryController(ILogger<PhotoLibraryController> logger, IClaimsHelper claimsHelper, IPhotoLibraryRepo photoLibraryRepo)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _photoLibraryRepo = photoLibraryRepo;
        }

        #endregion

        [HttpPost]
        [Route("GetImagesByFilters")]
        public IActionResult GetImagesByFilters([FromBody] PhotoFilterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _photoLibraryRepo.GetImagesByFilters(request);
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
                _logger.LogError($"PhotoLibraryController Filters - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);


        }

        [HttpGet]
        [Route("FillCustomerMappingData")]
        public IActionResult FillCustomerMappingData(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _photoLibraryRepo.FillCustomerMappingData(branchLocationId);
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
                _logger.LogError($"PhotoLibraryController FillCustomerMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);


        }

        [HttpGet]
        [Route("FillAFEMappingData")]
        public IActionResult FillAFEMappingData(long branchLocationId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _photoLibraryRepo.FillAFEMappingData(branchLocationId, customerId);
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
                _logger.LogError($"PhotoLibraryController FillAFEMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);


        }

        [HttpGet]
        [Route("FillServiceMappingData")]
        public IActionResult FillServiceMappingData(string AFENumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _photoLibraryRepo.FillServiceMappingData(Guid.Parse(AFENumberId));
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
                _logger.LogError($"PhotoLibraryController FillServiceMappingData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);


        }
    }
}
