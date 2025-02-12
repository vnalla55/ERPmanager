using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class VendorDashBoardController : ControllerBase
    {
        //Vendor Portal/Panel Controller 
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<VendorDashBoardController> _logger;
        private readonly IVendorRepo _vendorRepo;
        private readonly IVendorClaimHelper _vendorclaimsHelper;

        public VendorDashBoardController(ILogger<VendorDashBoardController> logger, IVendorRepo vendorRepo, IVendorClaimHelper vendorclaimsHelper)
        {
            _logger = logger;
            _vendorRepo = vendorRepo;
            _vendorclaimsHelper = vendorclaimsHelper;
        }
        #endregion

        #region Get VendorDashboard Data
        /// <summary>
        /// Retrieves dashboard data like TotalUnBilledPurchaseOrder,TotalNewPurchaseOrder for the logged-in vendor.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the dashboard data if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorDashboardData")]
        public IActionResult GetVendorDashboardData()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorId = _vendorclaimsHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                response = _vendorRepo.GetVendorDashboardData(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetVendorDashboardData failed.";

                _logger.LogError($"VendorDashBoardController GetVendorDashboardData - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
