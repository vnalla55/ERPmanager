using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class BillDotComController : ControllerBase
    {
        private readonly IBillDotComRepository _billDotComRepository;
        private readonly IClaimsHelper _claimsHelper;

        public BillDotComController(IBillDotComRepository billDotComRepository, IClaimsHelper claimsHelper)
        {
            _billDotComRepository = billDotComRepository;
            _claimsHelper = claimsHelper;
        }

       //[HttpPost]
       //[Route("Login")]
       //public async Task<IActionResult> Login()
        //{
        //    ApiResponseModel apiResponse = new ApiResponseModel();
        //    apiResponse =await _billDotComRepository.LoginToBillDotCom();
        //    return StatusCode(apiResponse.Code, apiResponse);
        //}


        [HttpGet("SyncBillDotComVendor")]
        public async Task<IActionResult> SyncBillDotComVendor()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse =await _billDotComRepository.SyncBillDotComVendor(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncBillDotComPaymentTerms")]
        public async Task<IActionResult> SyncBillDotComPaymentTerms()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComPaymentTerms(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncBillDotComLocations")]
        public async Task<IActionResult> SyncBillDotComLocations()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComLocations(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncBillDotComChartOfAccounts")]
        public async Task<IActionResult> SyncBillDotComChartOfAccounts()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComChartOfAccounts(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("PeriodicSyncBillDotComChartOfAccountsAUD")]
        public async Task<IActionResult> PeriodicSyncBillDotComChartOfAccountsAUD()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            //apiResponse = await _billDotComRepository.PeriodicSyncBillComChartOfAccountsAdd(Guid.Parse(userId), changesMadeby);
            //apiResponse = await _billDotComRepository.PeriodicSyncBillComChartOfAccountsUpdate(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }


        [HttpGet("SyncBillDotComBills")]
        public async Task<IActionResult> SyncBillDotComBills()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComBills(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncBillDotComBillPay")]
        public async Task<IActionResult> SyncBillDotComBillPay()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComBillPay(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncBillDotComBillAttachements")]
        public async Task<IActionResult> SyncBillDotComBillAttachements()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComBillAttachements(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncBillDotComBillNotes")]
        public async Task<IActionResult> SyncBillDotComBillNotes()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComBillNotes(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }


        [HttpGet("SyncBillDotComAccountingClass")]
        public async Task<IActionResult> SyncBillDotComAccountingClass()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComAccountingClass(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncBillDotComCustomers")]
        public async Task<IActionResult> SyncBillDotComCustomers()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();

            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComCustomers(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("SyncBillDotComBillApprovers")]
        public async Task<IActionResult> SyncBillDotComBillApprovers()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
            var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
            var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
            string changesMadeby = firstName + ' ' + lastName;
            apiResponse = await _billDotComRepository.SyncBillDotComBillApprovers(Guid.Parse(userId), changesMadeby);
            return StatusCode(apiResponse.Code, apiResponse);
        }

        [HttpGet("UpdateBillsIdsData")]
        public async Task<IActionResult> UpdateBillsIdsData()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = await _billDotComRepository.UpdateBillsIdsData();
            return StatusCode(apiResponse.Code, apiResponse);
        }


        [HttpGet("GetWriteToBillComSetting")]
        public IActionResult GetWriteToBillComSetting()
        {
            ApiResponseModel apiResponse = new ApiResponseModel();
            apiResponse = _billDotComRepository.GetWriteToBillComSetting();
            return StatusCode(apiResponse.Code, apiResponse);
        }

        #region Save & Update

        /// <summary>
        /// Insert or update solo to write bill.com setting in database.
        /// </summary>
        /// <param name="request"><see cref="SoloToBillDotComEnableViewModel"/>The SoloToBillDotComEnable model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update afe number message.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveSetting")]
        public IActionResult SaveSetting([FromBody] SoloToBillDotComEnableViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request != null)
                    response = _billDotComRepository.SaveSetting(request);
                else
                    response.Code = (int)HttpStatusCode.BadRequest;
            }
            catch (Exception)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

    }
}
