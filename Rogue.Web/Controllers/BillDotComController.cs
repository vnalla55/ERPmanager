using Microsoft.AspNetCore.Mvc;
using Rogue.Common.Models;
using System.Security.Claims;
using System;
using Microsoft.Extensions.Logging;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System.Net;
using Rogue.Common.Helper;
using Newtonsoft.Json;

namespace Rogue.Web.Controllers
{
    public class BillDotComController : Controller
    {
        private readonly ILogger<BillDotComController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;

        public BillDotComController(ILogger<BillDotComController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
        }

        public IActionResult Index()
        {
            var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
            var response = _apiHelper.GetAsync("BillDotCom/GetWriteToBillComSetting", tokenValue);
            if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
            {
                SoloToBillDotComEnableViewModel soloToBillDotComEnableViewModel = JsonConvert.DeserializeObject<SoloToBillDotComEnableViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                return View(soloToBillDotComEnableViewModel);
            }
            return View(new SoloToBillDotComEnableViewModel());
        }

        /// <summary>
        /// Saves or updates an setting entry based on the provided view model data.
        /// </summary>
        /// <param name="request">The <see cref="SoloToBillDotComEnableViewModel"/> view model containing the AFENumber data to be saved or updated.</param>
        /// <remarks>
        /// This method serializes the provided view model into a JSON string and sends it to the API for processing. 
        /// The API endpoint `BillDotCom/Save` is called to perform the save or update operation.
        /// The method returns a JSON response indicating the result of the operation. 
        /// If an error occurs during the operation, it logs the error and returns an internal server error response.
        /// </remarks>
        public IActionResult SaveOrUpdate(SoloToBillDotComEnableViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = _apiHelper.PostAsync("BillDotCom/SaveSetting", requestBody, tokenValue);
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
                _logger.LogError($"BillDotCom - SaveOrUpdate  {ex}");
                return Json(response);
            }
        }

        //public IActionResult ConnectBillDotCom()
        //{
        //    try
        //    {
        //        var response = _apiHelper.GetAsync("BillDotCom/Login");
        //        return Json(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"BillDotCom - ConnectBillDotCom  {ex.Message}");
        //        return Json(new ApiResponseModel());
        //    }
        //}

        public IActionResult SyncBillDotComVendor()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComVendor", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComVendor  {ex}");
                return Json(new ApiResponseModel() { Code=(int)HttpStatusCode.InternalServerError,Message=CommonString.InternalServerError});
            }
        }

        public IActionResult SyncBillDotComPaymentTerms()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComPaymentTerms", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComPaymentTerms  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }

        public IActionResult SyncBillDotComLocations()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComLocations", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComLocations  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }

        public IActionResult SyncBillDotComChartOfAccounts()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComChartOfAccounts", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComChartOfAccounts  {ex.Message}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }
        
        public IActionResult PeriodicSyncBillComChartOfAccountsAddUpdate()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/PeriodicSyncBillDotComChartOfAccountsAUD", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComChartOfAccounts  {ex.Message}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }



        public IActionResult SyncBillDotComBills()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComBills", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComBills  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }

        public IActionResult SyncBillDotComBillPay()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComBillPay", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComBillPay  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }

        public IActionResult SyncBillDotComBillAttachements()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComBillAttachements", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComBillAttachements  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }

        public IActionResult SyncBillDotComBillNotes()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComBillNotes", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComBillNotes  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }

        public IActionResult SyncBillDotComAccountingClass()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComAccountingClass", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComAccountingClass  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }

        public IActionResult SyncBillDotComCustomer()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComCustomers", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComCustomers  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }

        public IActionResult SyncBillDotComBillApprovers()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/SyncBillDotComBillApprovers", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - SyncBillDotComBillApprovers  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }



        public IActionResult UpdateBillsIdsData()
        {
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                var response = _apiHelper.GetAsync("BillDotCom/UpdateBillsIdsData", tokenValue);
                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"BillDotCom - UpdateBillsIdsData  {ex}");
                return Json(new ApiResponseModel() { Code = (int)HttpStatusCode.InternalServerError, Message = CommonString.InternalServerError });
            }
        }


        
    }
}
