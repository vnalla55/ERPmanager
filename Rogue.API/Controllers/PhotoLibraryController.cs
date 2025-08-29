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
using System.IO;
using Rogue.Common.DBModels;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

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
        private readonly IWebHostEnvironment _env; 
        private readonly IPhotoGalleryRepo _photoGalleryRepo;

        public PhotoLibraryController(ILogger<PhotoLibraryController> logger, IClaimsHelper claimsHelper, IPhotoLibraryRepo photoLibraryRepo, IWebHostEnvironment env, IPhotoGalleryRepo photoGalleryRepo )
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _photoLibraryRepo = photoLibraryRepo;
            _env = env; 
            _photoGalleryRepo = photoGalleryRepo;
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



        [HttpPost]
        [Route("SaveCanvas")]
        public ApiResponseModel SaveCanvas([FromBody]  CanvasModel data)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var bytes = Convert.FromBase64String(data.CanvasData);
               
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Resources/JobTicketDocuments");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, data.FileName);
                System.IO.File.WriteAllBytes(filePath, bytes);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController SaveCanvas - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        [HttpPost]
        [Route("SaveTags")]
        public ApiResponseModel SaveTags([FromBody] PhotoTagModel tagModel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _photoLibraryRepo.SaveTags(tagModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController SaveTags - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        [HttpGet]
        [Route("GetTagsAndCommentsByDocumentId")]
        public IActionResult GetTagsAndCommentsByDocumentId(long documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _photoLibraryRepo.GetTagsAndCommentsByDocumentId(documentId);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound; 
                } 
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController GetTagsAndCommentsByDocumentId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("SearchTagsByTxt")]
        public IActionResult SearchTagsByTxt(string q, int page = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _photoLibraryRepo.SearchTagsByTxt(q, page = 1);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController SearchTagsByTxt - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        
        [HttpGet]
        [Route("SearchJobTicketNo")]
        public async Task<IActionResult> SearchJobTicketNo(string q, int page = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _photoLibraryRepo.SearchJobTicketNo(q, page = 1);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController SearchJobTicketNo - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }  

        [HttpGet]
        [Route("GetUsers")]
        public async Task<IActionResult> GetUserAsync(string txt)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _photoLibraryRepo.GetUserAsync(txt);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController GetUserAsync - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("SaveComment")]
        public async Task<IActionResult> SaveCommentAsync([FromBody] CommentModel commentModel)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _photoLibraryRepo.SaveCommentAsync(commentModel);
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController GetUserAsync - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }


        [HttpGet]
        [Route("GetImageToEditItem")]
        public async Task<IActionResult> GetImageToEditItem([FromQuery] long imgId)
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
                if (response == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.NoRecordFound;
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
                    response.Code = (int)HttpStatusCode.BadRequest;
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
                    response.Code = (int)HttpStatusCode.BadRequest;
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
                    response.Code = (int)HttpStatusCode.BadRequest;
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
