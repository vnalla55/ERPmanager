using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.IRepository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class PhotoGalleryController : ControllerBase
    {

        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<PhotoGalleryController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IPhotoGalleryRepo _photoGalleryRepo;
        private readonly IWebHostEnvironment _env;

        public PhotoGalleryController(ILogger<PhotoGalleryController> logger, IClaimsHelper claimsHelper, IPhotoGalleryRepo photoGalleryRepo, IWebHostEnvironment env)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _photoGalleryRepo = photoGalleryRepo;
            _env = env;
        }

        #endregion


        [HttpGet]
        [Route("GetImageToEditItem")]
        public async Task<IActionResult> GetImageToEditItem([FromQuery]  long imgId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _photoGalleryRepo.GetImageToEditItemAsync(imgId);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController GetImageToEditItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        
        [HttpGet]
        [Route("SearchAFE")]
         public async Task<IActionResult> SearchAFEAsync([FromQuery] string afe)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _photoGalleryRepo.SearchAFEAsync(afe);
                if (response == null )
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = "response null";
                }
                if (response != null && response.Code!=200)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = response;
                } 
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController SearchAFEAsync - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("SearchServiceItem")]
        public async Task<IActionResult> SearchServiceItemAsync([FromQuery] string serviceItem, [FromQuery] string afe)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _photoGalleryRepo.SearchServiceItemAsync(serviceItem, afe);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController SearchServiceItemAsync - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("Save")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> save(List<IFormFile> files, [FromForm] string documentModel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _photoGalleryRepo.save(files, documentModel);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController SearchServiceItemAsync - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("updateItem")]
        public async Task<IActionResult> updateItemAsync([FromBody] PhotoGalleryItemUpdateModel photoGalleryItem)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _photoGalleryRepo.updateItemAsync(photoGalleryItem);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController updateItemAsync - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
    }
}
