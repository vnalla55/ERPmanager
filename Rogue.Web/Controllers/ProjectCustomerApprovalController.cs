using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Web.Helpers;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.Web.Controllers
{
    public class ProjectCustomerApprovalController : Controller
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProjectCustomerApprovalController> _logger;
        private readonly IApiHelper _apiHelper;

        public ProjectCustomerApprovalController(ILogger<ProjectCustomerApprovalController> logger, IApiHelper apiHelper, HttpClient httpClient)
        {
            _logger = logger;
            _apiHelper = apiHelper;
            _httpClient = httpClient;
        }
        #endregion

        public async Task<IActionResult> CustomerApproval(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _apiHelper.GetAsync("ProjectCustomerApproval/GetQuoteCustomerApprovalData?projectId=" + projectId);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    GetQuoteCustomerApprovalInfoViewModel quoteCustomerApprovalInfoViewModel = JsonConvert.DeserializeObject<GetQuoteCustomerApprovalInfoViewModel>(response.Data.ToString());
                    return View(quoteCustomerApprovalInfoViewModel);
                }
                else
                {
                    return View(new GetQuoteCustomerApprovalInfoViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectCustomerApproval - CustomerApproval  {ex.Message}");
                return View(new GetQuoteCustomerApprovalInfoViewModel());
            }
            
        }


        public async Task<IActionResult> ProjectCustomerApproveReject(Guid id, int status, string reason = "")
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ApproveRejectViewModel approveRejectViewModel = new ApproveRejectViewModel
                {
                    Id = id,
                    ApprovedStatus = status,
                    RejectReason = reason
                };
                string requestBody = JsonConvert.SerializeObject(approveRejectViewModel, Formatting.Indented);
                response = await _apiHelper.PostAsync("ProjectCustomerApproval/ChangeCustomerApprovedStatus", requestBody);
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
                _logger.LogError($"ProjectCustomerApproval - ProjectCustomerApproveReject  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> DownloadPdf(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return BadRequest("File path is required.");
            }

            try
            {
                // Download the file from the URL
                var response = await _httpClient.GetAsync(filePath);
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound("File could not be retrieved.");
                }

                var fileBytes = await response.Content.ReadAsByteArrayAsync();
                var fileName = Path.GetFileName(filePath);

                return File(fileBytes, "application/pdf", "Estimate.pdf");
            }
            catch (HttpRequestException)
            {
                return StatusCode(500, "An error occurred while retrieving the file.");
            }
        }


    }
}
