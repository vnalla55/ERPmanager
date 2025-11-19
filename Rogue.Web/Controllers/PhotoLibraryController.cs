using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.Web.Helpers;
using System.Net.Http;
using Rogue.Web.Models;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Threading.Tasks;
using System.Text;
using Rogue.Common.DBModels;
using DocumentFormat.OpenXml.Office2016.Excel;
using System.IO;

namespace Rogue.Web.Controllers
{
    public class PhotoLibraryController : Controller
    {
        private readonly ILogger<PhotoLibraryController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private readonly HttpClient _httpClient;


        public PhotoLibraryController(ILogger<PhotoLibraryController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, HttpClient httpClient)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index([FromQuery] PhotoFilterViewModel request)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                var data = JsonConvert.SerializeObject(request, Formatting.Indented);

                response = await _apiHelper.PostAsync("PhotoLibrary/GetImagesByFilters", data, tokenValue);

                ViewBag.BranchLocationId = request.BranchLocationId;
                ViewBag.AFENumberId = request.AFENumberId; 
                ViewBag.JobTicketId = request.JobTicketId;
                ViewBag.CustomerId = request.CustomerId;
                ViewBag.ServiceItemId = request.ServiceItemId;
                ViewBag.StartDate = request.StartDate;
                ViewBag.EndDate = request.EndDate;
                ViewBag.PageNumber = request.PageNumber;
                ViewBag.Tag = request.Tag;


                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    PhotoLibraryViewModel jobTicketViewModel = JsonConvert.DeserializeObject<PhotoLibraryViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View(jobTicketViewModel);
                }
                else
                {
                    ViewBag.IsViewOnly = false;
                    return View(new PhotoLibraryViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - Index  {ex.Message}");
                ViewBag.IsViewOnly = false;
                return View(new PhotoLibraryViewModel());
            }
        }

        public async Task<IActionResult> GetImagesByFilters([FromQuery] PhotoFilterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                var data = JsonConvert.SerializeObject(request, Formatting.Indented);

                response = await _apiHelper.PostAsync("PhotoLibrary/GetImagesByFilters", data, tokenValue);

                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - GetImagesByFilters  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> FillCustomerMappingData(long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoLibrary/FillCustomerMappingData?branchLocationId=" + branchLocationId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - GetBranchMappingData  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> FillAFEMappingData(long branchLocationId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoLibrary/FillAFEMappingData?branchLocationId=" + branchLocationId + "&customerId=" + customerId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - FillAFEMappingData  {ex.Message}");
                return Json(response);
            }
        }


        public async Task<IActionResult> FillServiceMappingData(string AFENumberId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoLibrary/FillServiceMappingData?AFENumberId=" + AFENumberId, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK)
                {
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - FillAFEMappingData  {ex.Message}");
                return Json(response);
            }
        } 

        [HttpPost]
        public async Task<IActionResult> SaveCanvas([FromBody] CanvasModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string requestBody = JsonConvert.SerializeObject(model);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PhotoLibrary/SaveCanvas", requestBody, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - SaveCanvas  {ex.Message}");
            }
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> SaveTags(PhotoTagModel model)
        {
            ApiResponseModel response = new ApiResponseModel();
            if (model == null)
            {
                response.Code = (int)HttpStatusCode.BadRequest;
                return Json(response);
            }

            try
            {
                string requestBody = JsonConvert.SerializeObject(model, Formatting.Indented);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PhotoLibrary/SaveTags", requestBody, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - SaveTags  {ex.Message}");
            }
            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetTagsAndCommentsByDocumentId(long documentId)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoLibrary/GetTagsAndCommentsByDocumentId?documentId=" + documentId, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - GetTagsAndCommentsByDocumentId  {ex.Message}");
            }
            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> SearchTagsByTxt(string q, int page = 1)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoLibrary/SearchTagsByTxt?q=" + q + "&page=" + page, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - SearchTagsByTxt  {ex.Message}");
            }
            return Json(response);
        }


        [HttpGet]
        public async Task<IActionResult> SearchJobTicketNo(string q, int page = 1)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoLibrary/SearchJobTicketNo?q=" + q + "&page=" + page, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - SearchJobTicketNo  {ex.Message}");
            }
            return Json(response);
        } 

        [HttpGet]
        public async Task<IActionResult> GetUsersAsync([FromQuery] string txt)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("PhotoLibrary/GetUsers?txt=" + txt, tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - GetUsersAsync  {ex.Message}");
            }
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCommentAsync([FromBody] CommentModel request)
        {
            ApiResponseModel response = new ApiResponseModel();

            try
            {
                request.CreatedBy = UserSession.UserID.ToString();
                string requestBody = JsonConvert.SerializeObject(request);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.PostAsync("PhotoLibrary/SaveComment", requestBody , tokenValue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"PhotoLibraryController - SaveComment  {ex.Message}");
            }
            return Json(response);
        } 
    }
}
