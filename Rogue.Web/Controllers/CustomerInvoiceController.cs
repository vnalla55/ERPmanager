using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Rogue.Common.Models;
using System.Net;
using System;
using Microsoft.Extensions.Logging;
using Rogue.Web.Helpers;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;

namespace Rogue.Web.Controllers
{
    public class CustomerInvoiceController : Controller
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly HttpClient _httpClient;
        private readonly ILogger<CustomerInvoiceController> _logger;
        private readonly IApiHelper _apiHelper;


        public CustomerInvoiceController(ILogger<CustomerInvoiceController> logger, IApiHelper apiHelper, HttpClient httpClient)
        {
            _logger = logger;
            _apiHelper = apiHelper;
            _httpClient = httpClient;
        }
        #endregion

        public async Task<IActionResult> InvoiceSummary(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _apiHelper.GetAsync("CustomerInvoice/GetInvoiceSummaryData?invoiceId=" + invoiceId);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    CustomerInvoiceSummaryViewModel customerInvoiceSummary = JsonConvert.DeserializeObject<CustomerInvoiceSummaryViewModel>(response.Data.ToString());
                    return View(customerInvoiceSummary);
                }
                else
                {
                    return View(new CustomerInvoiceSummaryViewModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerInvoice - InvoiceSummary  {ex.Message}");
                return View(new CustomerInvoiceSummaryViewModel());
            }
        }

        public async Task<IActionResult> GetSendInvoiceLink(Guid invoiceId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = await _apiHelper.GetAsync("CustomerInvoice/GetSendInvoiceLink?invoiceId=" + invoiceId);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    return Json(response);
                }
                else
                {
                    return Json(new ApiResponseModel());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerInvoice - GetSendInvoiceLink  {ex.Message}");
                return View(new ApiResponseModel());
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

                return File(fileBytes, "application/pdf", "Invoice.pdf");
            }
            catch (HttpRequestException)
            {
                return StatusCode(500, "An error occurred while retrieving the file.");
            }
        }
    }
}
