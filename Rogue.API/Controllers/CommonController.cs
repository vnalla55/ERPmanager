using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class CommonController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<CommonController> _logger;
        private readonly ICommonRepo _commonRepo;
        private readonly IClaimsHelper _claimsHelper;

        public CommonController(ILogger<CommonController> logger, ICommonRepo commonRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _commonRepo = commonRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetGridViewColumnDynamic

        /// <summary>
        /// Get Dynamic column visible list base on it's grid name and current user
        /// </summary>
        /// <param name="gridName">Perticular page grid identifier</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the gridName is empty or no value.
        /// - A 404 status code if the gridName is wrong.
        /// - A 200 status code if the retrieval is successful, with the Dynamic column visible list data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetGridViewColumnDynamic")]
        public IActionResult GetGridViewColumnDynamic(string gridName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(gridName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _commonRepo.GetGridViewColumnDynamic(gridName, Guid.Parse(userId));

            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetGridViewColumnDynamic - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetMultiGridViewColumnDynamic

        /// <summary>
        /// Get Dynamic column visible list for multiple grid base on it's grid names and current user
        /// </summary>
        /// <param name="gridNames">Perticular page grid names identifier</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the gridNames is empty or no value.
        /// - A 404 status code if the gridNames is wrong.
        /// - A 200 status code if the retrieval is successful, with the Dynamic column visible list data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetMultiGridViewColumnDynamic")]
        public IActionResult GetMultiGridViewColumnDynamic(string gridNames)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(gridNames))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _commonRepo.GetMultiGridViewColumnDynamic(gridNames, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetMultiGridViewColumnDynamic - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add GridViewColumnDynamic

        /// <summary>
        /// Insert or update grid column list with visibility,displayname,sortorder etc in database.
        /// </summary>
        /// <param name="request"><see cref="AddGirdColumn"/>The GirdColumn model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with grid save successfully message insert or update record in database.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveGridColumn")]
        public IActionResult SaveGridColumn(AddGirdColumn request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.GridName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _commonRepo.SaveOrUpdateColumn(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GridViewColumnDynamic SaveGridColumn - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetAllMenuItems

        /// <summary>
        ///  Get all menu with it's link for direct redirect 
        /// </summary>
        /// <param name="menuName">For perticular menu like PurchaseOrder,JobTicket etc..</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 404 status code if the menuName is invalid.
        /// - A 200 status code if the retrieval is successful, with the menu with it's link data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAllMenuItems")]
        public IActionResult GetAllMenuItems(string menuName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllMenuItems(menuName);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllMenuItems - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Grid DDl Filter

        #region GetAllCustomersList

        /// <summary>
        /// Get all customer list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with customer dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllCustomersList")]
        public IActionResult GetAllCustomersList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllCustomersList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllCustomersList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCustomerForemanList

        /// <summary>
        /// Get all customer foreman list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with customer foreman dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllCustomerForemanList")]
        public IActionResult GetAllCustomerForemanList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllCustomerForemanList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllCustomerForemanList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllSupervisorsList

        /// <summary>
        /// Get all supervisor list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with supervisor dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllSupervisorsList")]
        public IActionResult GetAllSupervisorsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllSupervisorsList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllSupervisorsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllLeaseLocsList

        /// <summary>
        /// Get all lease location list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with lease location dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllLeaseLocsList")]
        public IActionResult GetAllLeaseLocsList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllLeaseLocsList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllLeaseLocsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllBillTypesList

        /// <summary>
        /// Get all bill type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with bill type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllBillTypesList")]
        public IActionResult GetAllBillTypesList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllBillTypesList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllSupervisorsList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetAllClassTypesList

        /// <summary>
        /// Get all class type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with class type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllClassTypesList")]
        public IActionResult GetAllClassTypesList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllClassTypesList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllClassTypesList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetAllJTNoList

        /// <summary>
        /// Get all jobticket number list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with jobticket number dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTNoList")]
        public IActionResult GetAllJTNoList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllJTNoList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllJTNoList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetAllJTOrderBy

        /// <summary>
        /// Get all jobticket order by list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with jobticket order by dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTOrderBy")]
        public IActionResult GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllJTOrderBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllJTNoList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllJTAFE

        /// <summary>
        /// Get all jobticket afe list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with jobticket afe dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTAFE")]
        public IActionResult GetAllJTAFE()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllJTAFE();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllJTAFE - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllJTInvoice

        /// <summary>
        /// Get all jobticket invoice no list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with jobticket invoice no dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTInvoice")]
        public IActionResult GetAllJTInvoice()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllJTInvoice();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllJTInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCity

        /// <summary>
        /// Get all city list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with city dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllCity")]
        public IActionResult GetAllCity()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllCity();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllCity - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllState

        /// <summary>
        /// Get all state list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with state dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllState")]
        public IActionResult GetAllState()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllState();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllState - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCountry

        /// <summary>
        /// Get all country list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with country dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllCountry")]
        public IActionResult GetAllCountry()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllCountry();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllCountry - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllEmployeeTitleFilterList

        /// <summary>
        /// This is use for grid column employee title dropdown filter
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with employee title dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllEmployeeTitleFilterList")]
        public IActionResult GetAllEmployeeTitleFilterList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllEmployeeTitleFilterList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllEmployeeTitleFilterList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllVendorNameList

        /// <summary>
        /// Get all vendor name list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with vendor name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllVendorNameList")]
        public IActionResult GetAllVendorNameList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllVendorNameList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllVendorNameList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllVendorIDList

        /// <summary>
        /// Get all vendor id's list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with vendor id's dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllVendorIDList")]
        public IActionResult GetAllVendorIDList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllVendorIDList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllVendorIDList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllVendorClassTypeList

        /// <summary>
        /// Get all vendor class type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with vendor class type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllVendorClassTypeList")]
        public IActionResult GetAllVendorClassTypeList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllVendorClassTypeList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllVendorClassTypeList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllPaymentCycle

        /// <summary>
        /// Get all payment cycle list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with payment cycle dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllPaymentCycle")]
        public IActionResult GetAllPaymentCycle()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllPaymentCycle();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllPaymentCycle - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetAllParentAccountType

        /// <summary>
        /// Get all parent account type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with parent account type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllParentAccountType")]
        public IActionResult GetParentAllAccountType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllParentAccountType();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllParentAccountType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllAccountType

        /// <summary>
        /// Get all account type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with account type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllAccountType")]
        public IActionResult GetAllAccountType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllAccountType();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllAccountType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllAccountSubType

        /// <summary>
        /// Get all account sub type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with account sub type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllAccountSubType")]
        public IActionResult GetAllAccountSubType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllAccountSubType();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllSubType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllAccountDetailType

        /// <summary>
        /// Get all account detail type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with account detail type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllAccountDetailType")]
        public IActionResult GetAllAccountDetailType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllAccountDetailType();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllAccountDetailType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllGLName

        /// <summary>
        /// Get all gl name list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with gl name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllGLName")]
        public IActionResult GetAllGLName()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllGLName();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllGLName - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllGLCode

        /// <summary>
        /// Get all gl code list
        /// </summary> 
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with gl code dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllGLCode")]
        public IActionResult GetAllGLCode()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllGLCode();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllGLCode - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllHaulerName

        /// <summary>
        /// Get all hauler name list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with hauler name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllHaulerName")]
        public IActionResult GetAllHaulerName()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllHaulerName();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllHaulerName - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region GetAllGLType

        /// <summary>
        /// Gat all gl type list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with gl type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllGLType")]
        public IActionResult GetAllGLType()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllGLType();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllGLType - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllItemClass

        /// <summary>
        /// Get all item class list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item class dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllItemClass")]
        public IActionResult GetAllItemClass()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllItemClass();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllItemClass - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetItemClassByBranch
        /// <summary>
        /// Get all item class list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item class dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetItemClassByBranch")]
        public IActionResult GetItemClassByBranch(long branchId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetItemClassByBranch(branchId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetItemClassByBranch - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        #region GetAllItemCat

        /// <summary>
        /// Get all item category list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item category dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("GetAllItemCat")]
        public IActionResult GetAllItemCat()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetAllItemCat();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetAllItemCat - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectBidClassNumberFilter

        /// <summary>
        /// This is use for grid column project bid class number dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project bid class number dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectBidClassNumberFilter")]
        public IActionResult ProjectBidClassNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectBidClassNumberFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectBidClassNumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectBidClassNameFilter

        /// <summary>
        /// This is use for grid column project bid class name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project bid class name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectBidClassNameFilter")]
        public IActionResult ProjectBidClassNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectBidClassNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectBidClassNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectBidItemNumberFilter

        /// <summary>
        /// This is use for grid column project bid item number dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project bid item number dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectBidItemNumberFilter")]
        public IActionResult ProjectBidItemNumberFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectBidItemNumberFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectBidItemNumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectBidItemNameFilter

        /// <summary>
        /// This is use for grid column project bid item name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project bid item name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectBidItemNameFilter")]
        public IActionResult ProjectBidItemNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectBidItemNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectBidItemNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectBidClassFilter

        /// <summary>
        /// This is use for grid column project bid class dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project bid class dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectBidClassFilter")]
        public IActionResult ProjectBidClassFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectBidClassFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectBidClassFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectNameFilter

        /// <summary>
        /// This is use for grid column project name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with  project name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectNameFilter")]
        public IActionResult ProjectNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectCustomerNameFilter

        /// <summary>
        /// This is use for grid column project customer dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project customer name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectCustomerNameFilter")]
        public IActionResult ProjectCustomerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectCustomerNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectCustomerNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectContactNameFilter

        /// <summary>
        /// This is use for grid column project contact name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project contact name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectContactNameFilter")]
        public IActionResult ProjectContactNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectContactNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectContactNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectQuoteNameFilter
        /// <summary>
        /// This is use for grid column project quote name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project quote name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectQuoteNameFilter")]
        public IActionResult ProjectQuoteNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectQuoteNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectQuoteCustomerNameFilter

        /// <summary>
        /// This is use for grid column project quote customer name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project quote customer name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectQuoteCustomerNameFilter")]
        public IActionResult ProjectQuoteCustomerNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectQuoteCustomerNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectQuoteCustomerNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ProjectTypeFilter

        /// <summary>
        /// This is use for grid column project type dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project type dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectTypeFilter")]
        public IActionResult ProjectTypeFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectTypeFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ProjectQuoteContactNameFilter

        /// <summary>
        /// This is use for grid column project quote contact name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with project quote contact name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ProjectQuoteContactNameFilter")]
        public IActionResult ProjectQuoteContactNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ProjectQuoteContactNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ProjectQuoteContactNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AssetCategoryListFilter

        /// <summary>
        /// This is use for grid column asset category dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with asset category dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("AssetCategoryListFilter")]
        public IActionResult AssetCategoryListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.AssetCategoryListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ItemCategoryListFilter

        /// <summary>
        /// This is use for grid column item category dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with item category dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ItemCategoryListFilter")]
        public IActionResult ItemCategoryListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ItemCategoryListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ItemCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AssetLocationListFilter

        /// <summary>
        /// This is use for grid column asset location dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with asset location dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("AssetLocationListFilter")]
        public IActionResult AssetLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.AssetLocationListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AssetBrachLocationListFilter

        /// <summary>
        /// This is use for grid column asset brach location dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with asset brach location dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("AssetBrachLocationListFilter")]
        public IActionResult AssetBrachLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.AssetBrachLocationListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetBrachLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region ManageAssetIdsListFilter

        /// <summary>
        /// This is use for grid column manage asset ids dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset ids dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetIdsListFilter")]
        public IActionResult ManageAssetIdsListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetIdsListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAseetItemDescriptionListFilter

        /// <summary>
        /// This is use for grid column manage aseet item description dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset ids dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAseetItemDescriptionListFilter")]
        public IActionResult ManageAseetItemDescriptionListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAseetItemDescriptionListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ItemCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetBrandListFilter

        /// <summary>
        /// This is use for grid column manage asset brand dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset brand dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetBrandListFilter")]
        public IActionResult ManageAssetBrandListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetBrandListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetPurchasedFromListFilter

        /// <summary>
        /// This is use for grid column manage asset purchased from dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset purchased from dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found. 
        /// </returns>
        [HttpGet]
        [Route("ManageAssetPurchasedFromListFilter")]
        public IActionResult ManageAssetPurchasedFromListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetPurchasedFromListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetBrachLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetModelListFilter

        /// <summary>
        /// This is use for grid column manage asset model dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset model dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetModelListFilter")]
        public IActionResult ManageAssetModelListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetModelListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ManageAssetSerialListFilter

        /// <summary>
        /// This is use for grid column manage asset serial dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset serial dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetSerialListFilter")]
        public IActionResult ManageAssetSerialListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetSerialListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ItemCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetBranchLocationListFilter

        /// <summary>
        /// This is use for grid column manage asset branch location dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset branch location dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found./// </returns>
        [HttpGet]
        [Route("ManageAssetBranchLocationListFilter")]
        public IActionResult ManageAssetBranchLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetBranchLocationListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetLocationListFilter

        /// <summary>
        /// This is use for grid column manage asset location dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset location dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetLocationListFilter")]
        public IActionResult ManageAssetLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetLocationListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetBrachLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ManageAssetCategoryListFilter

        /// <summary>
        /// This is use for grid column manage asset category dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset category dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetCategoryListFilter")]
        public IActionResult ManageAssetCategoryListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetCategoryListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetDepartmentListFilter

        /// <summary>
        /// This is use for grid column manage asset department dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset department dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetDepartmentListFilter")]
        public IActionResult ManageAssetDepartmentListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetDepartmentListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ItemCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ManageAssetAssignedToListFilter

        /// <summary>
        /// This is use for grid column manage asset assigned to dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset assigned to dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetAssignedToListFilter")]
        public IActionResult ManageAssetAssignedToListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetAssignedToListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetStatusListFilter

        /// <summary>
        /// This is use for grid column manage asset status dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset status dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetStatusListFilter")]
        public IActionResult ManageAssetStatusListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetStatusListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetBrachLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetRelationListFilter

        /// <summary>
        /// This is use for grid column manage asset relation dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset relation dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetRelationListFilter")]
        public IActionResult ManageAssetRelationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetRelationListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetLeaseToListFilter

        /// <summary>
        /// This is use for grid column manage asset leaseto dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset leaseto dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetLeaseToListFilter")]
        public IActionResult ManageAssetLeaseToListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetLeaseToListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController ItemCategoryListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetCustomerLocationListFilter

        /// <summary>
        /// This is use for grid column manage asset customer location dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset customer location dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetCustomerLocationListFilter")]
        public IActionResult ManageAssetCustomerLocationListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetCustomerLocationListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ManageAssetCreatedByListFilter

        /// <summary>
        /// This is use for grid column manage asset created by filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with manage asset created by dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("ManageAssetCreatedByListFilter")]
        public IActionResult ManageAssetCreatedByListFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.ManageAssetCreatedByListFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController AssetBrachLocationListFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #endregion

        #region GetUserDashboardData

        /// <summary>
        /// This is use for get dashboard data like customer count etc..
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 404 status code if the data not found.
        /// - A 200 status code if the retrieval is successful, with the dashboard data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetUserDashboardData")]
        public IActionResult GetUserDashboardData()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetUserDashboardData();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetUserDashboardData - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        /// <summary>
        /// This is use for get Icon norification list
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 404 status code if the data not found.
        /// - A 200 status code if the retrieval is successful, with the icon notification list data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("GetIconNotificationList")]
        public IActionResult GetIconNotificationList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _commonRepo.GetIconNotificationList(Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GetIconNotificationList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("SaveGridColumnWidth")]
        public IActionResult SaveGridColumnWidth(AddGridColumnRequest request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.GridName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _commonRepo.SaveOrUpdateColumnWidth(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CommonController GridViewColumnDynamic SaveGridColumn - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        [HttpGet]
        [Route("GetCustomersListByBranch")]
        public IActionResult GetCustomersListByBranch([FromQuery] List<long> branchIds)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _commonRepo.GetCustomersByBranchIds(branchIds);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"AFENumberController GetAllCustomersList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpGet]
        [Route("GetSubCustomersByCustomerId")]
        public IActionResult GetSubCustomersByCustomerId(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var subCustomers = _commonRepo.GetSubCustomersByParent(customerId);

                response.Code = (int)HttpStatusCode.OK;
                response.Data = subCustomers;
                response.Message = "SubCustomers loaded successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"AFENumberController GetSubCustomersByCustomerId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Error while fetching subcustomers.";
            }

            return StatusCode(response.Code, response);
        }

    }
}
