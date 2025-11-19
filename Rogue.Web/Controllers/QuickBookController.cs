using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Models;
using Rogue.Web.Helpers;
using System.Net;
using System.Security.Claims;
using Rogue.Web.Models;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Collections.Specialized;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;

namespace Rogue.Web.Controllers
{
    public class QuickBookController : Controller
    {
        private readonly ILogger<JobTicketController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public QuickBookController(ILogger<JobTicketController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }
        public async Task<IActionResult> Index()
        {
            if (TempData["Message"] != null)
                ViewBag.Message = (string)TempData["Message"];
            var response = await _apiHelper.GetAsync("QuickBook/GetSyncSetting");
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                QuickBookSoloToQBEnableViewModel quickBookSoloToQBEnable = JsonConvert.DeserializeObject<QuickBookSoloToQBEnableViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                return View(quickBookSoloToQBEnable);
            }
            return View(new QuickBookSoloToQBEnableViewModel());
        }

        /// <summary>
        /// Saves or updates an AFENumber entry based on the provided view model data.
        /// </summary>
        /// <param name="request">The <see cref="AFENumberViewModel"/> view model containing the AFENumber data to be saved or updated.</param>
        /// <remarks>
        /// This method serializes the provided view model into a JSON string and sends it to the API for processing. 
        /// The API endpoint `AFENumber/Save` is called to perform the save or update operation.
        /// The method returns a JSON response indicating the result of the operation. 
        /// If an error occurs during the operation, it logs the error and returns an internal server error response.
        /// </remarks>
        /// <returns>
        /// A JSON response indicating the success or failure of the save or update operation. 
        /// The response contains the status code and any relevant data or error messages.
        /// </returns>
        public async Task<IActionResult> SaveOrUpdate(QuickBookSoloToQBEnableViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("QuickBook/SaveSetting", requestBody, tokenValue);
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;
                _logger.LogError($"AFENumber - SaveOrUpdate  {ex.Message}");
                return Json(response);
            }
        }

        public async Task<IActionResult> ConnectQB()
        {
            ApiResponseModel response = new ApiResponseModel();
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            response = await _apiHelper.GetAsync("QuickBook/authorize");
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                return Json(response);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> CallBack()
        {
            string query = Request.QueryString.Value ?? "";
            var parsed = QueryHelpers.ParseQuery(query);
            if (parsed.TryGetValue("code", out var codeVals) && parsed.TryGetValue("realmId", out var realmVals))
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync($"QuickBook/callback?request={realmVals}&code={codeVals}");
                TempData["Message"] = response.Message;
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> SyncQuickBookInvoiceWithUs()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookInvoiceWithUs");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookInvoiceWithUs  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> UpdatePaymentwithInvoice()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/UpdatePaymentwithInvoice");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookInvoiceWithUs  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookInvoiceWithUsAll()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookInvoiceWithUsAll");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookInvoiceWithUs  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> UpdateSyncQuickBookInvoiceWithUs()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/UpdateSyncQuickBookInvoiceWithUs");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - UpdateSyncQuickBookInvoiceWithUs  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickInvoiceAttachmentsWithUs()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickInvoiceAttachmentsWithUs");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickInvoiceAttachmentsWithUs  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookProduct()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookProduct");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookProduct  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookAccount()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookAccount");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookAccount  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookCustomer()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookCustomer", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookCustomer  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> UpdateSyncQuickBookCustomer()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/UpdateSyncQuickBookCustomer", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - UpdateSyncQuickBookCustomer  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookPayment()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookPayment");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookPayment  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookExpense()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookExpense");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookExpense  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickExpenseBill()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickExpenseBill");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickExpenseBill  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookExpenseBillPayment()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookExpenseBillPayment");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookExpenseBillPayment  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookVendorUs()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookVendorUs");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookVendorUs  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookUserUs()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookUserUs");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookUserUs  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }

        public async Task<IActionResult> SyncQuickBookExpenseAttachmentUs()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = await _apiHelper.GetAsync("QuickBook/SyncQuickBookExpenseAttachmentUs");
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"QuickBook - SyncQuickBookExpenseAttachmentUs  {ex.Message}");
                return Json(new ApiResponseModel());
            }
        }
    }
}
