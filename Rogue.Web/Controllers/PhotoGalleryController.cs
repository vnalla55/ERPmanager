using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.POIFS.FileSystem;
using Rogue.Common.Models;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    public class PhotoGalleryController : Controller
    {

        private readonly ILogger<PhotoGalleryController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly HttpClient _httpClient;

        public PhotoGalleryController(ILogger<PhotoGalleryController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, HttpClient httpClient)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index(long imgId = 0)
        {
            if (imgId > 0)
            {
                ApiResponseModel response = new ApiResponseModel();
                try
                {
                    var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                    response = await _apiHelper.GetAsync("PhotoGallery/GetImageToEditItem?imgId=" + imgId, tokenValue); 
                    var jobTicketDocument  = JsonConvert.DeserializeObject<PhotoGalleryItemModel>(response.Data.ToString());
                    ViewBag.PhotoModel = jobTicketDocument;
                    ViewBag.DocumentId = imgId;
                }
                catch (Exception ex)
                {
                    _logger.LogError($"PhotoGalleryController - SearchAFEAsync  {ex.Message}");
                }
            }
            
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SearchAFEAsync(string afe, int page = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoGallery/SearchAFE?afe=" + afe, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController - SearchAFEAsync  {ex.Message}");
            }
            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchServiceItemAsync(string serviceItem, string afe, int page = 1)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoGallery/SearchServiceItem?serviceItem=" + serviceItem + "&afe=" + afe, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController - SearchServiceItemAsync  {ex.Message}");
            }
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> UploadJobTicketDocs(List<IFormFile> files, [FromForm] string documentModel)
        {
            ApiResponseModel response = new ApiResponseModel();
            var jobTicketDocuments = JsonConvert.DeserializeObject<List<JobTicketDocumentsRequestModel>>(documentModel);
            string userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
             jobTicketDocuments.ForEach(d => d.CreatedBy = userId);             
               

            MultipartFormDataContent multiContent = new MultipartFormDataContent();
            var json = JsonConvert.SerializeObject(jobTicketDocuments);
            multiContent.Add(new StringContent(json, Encoding.UTF8, "application/json"), "documentModel");
            foreach (var file in files)
            {
                var stream = file.OpenReadStream();
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                multiContent.Add(fileContent, "files", file.FileName);
            }

            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = _apiHelper.PostFormDataAsync(multiContent, "PhotoGallery/Save", tokenValue).Result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController - UploadJobTicketDocs  {ex.Message}");
            }
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> updateItemAsync([FromBody] PhotoGalleryItemUpdateModel request)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            { 
                string requestBody = JsonConvert.SerializeObject(request);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PhotoGallery/updateItem", requestBody, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoGalleryController - updateItemAsync  {ex.Message}");
            }
            return Json(response);
        } 
    }
}
