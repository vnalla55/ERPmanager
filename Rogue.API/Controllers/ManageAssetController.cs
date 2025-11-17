using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ManageAssetController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ManageAssetController> _logger;
        private readonly IManageAssetRepo _manageRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ManageAssetController(ILogger<ManageAssetController> logger, IManageAssetRepo manageRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _manageRepo = manageRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Manage Asset List
        /// <summary>
        /// Retrieves a list of assets managed by the user based on search criteria.
        /// </summary>
        /// <param name="request">The search criteria for retrieving the asset list.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of managed assets.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpPost]
        [Route("ManageAssetList")]
        public IActionResult ManageAssetList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;
                var result = _manageRepo.ManageAssetList(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetProjects - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get Ticket Details Of Asset
        /// <summary>
        /// Retrieves all ticket details associated with a specific asset based on search criteria.
        /// </summary>
        /// <param name="request">The search criteria for retrieving the ticket details of the asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the ticket details for the asset.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during retrieval.
        /// </returns>
        [HttpPost]
        [Route("GetTicketDetailsOfAsset")]
        public IActionResult GetTicketDetailsOfAsset([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;
                var result = _manageRepo.GetTicketDetailsOfAsset(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetTicketDetailsOfAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Methods of Asset Events

        #region Lost Asset
        /// <summary>
        /// Saves information about lost assets, including details on the assets assigned to the user.
        /// </summary>
        /// <param name="request">The details of the lost assets, including assigned asset IDs and other relevant information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or if no assigned asset IDs are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveLostAsset")]
        public IActionResult SaveLostAsset([FromBody] LostAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                request.CreatedBy = Guid.Parse(userId);

                response = _manageRepo.SaveLostAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveLostAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Found Asset
        /// <summary>
        /// Saves information about found assets, including details on the assets assigned to the user.
        /// </summary>
        /// <param name="request">The details of the found assets, including assigned asset IDs and other relevant information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or if no assigned asset IDs are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveFoundAsset")]
        public IActionResult SaveFoundAsset([FromBody] FoundAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                request.CreatedBy = Guid.Parse(userId);

                response = _manageRepo.SaveFoundAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveFoundAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Repair Asset
        /// <summary>
        /// Saves information about assets that are in repair, including details on the assets assigned to the user.
        /// </summary>
        /// <param name="request">The details of the assets in repair, including assigned asset IDs and other relevant information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or if no assigned asset IDs are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveRepairAsset")]
        public IActionResult SaveRepairAsset([FromBody] RepairAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                request.CreatedBy = Guid.Parse(userId);

                response = _manageRepo.SaveRepairAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveRepairAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Broken Asset
        /// <summary>
        /// Saves information about assets that are broken, including details on the assets assigned to the user.
        /// </summary>
        /// <param name="request">The details of the broken assets, including assigned asset IDs and other relevant information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or if no assigned asset IDs are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveBrokenAsset")]
        public IActionResult SaveBrokenAsset([FromBody] BrokenAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                request.CreatedBy = Guid.Parse(userId);

                response = _manageRepo.SaveBrokenAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveBrokenAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Dispose Asset
        /// <summary>
        /// Saves information about assets that are disposed of, including details on the assets assigned to the user.
        /// </summary>
        /// <param name="request">The details of the disposed assets, including assigned asset IDs and other relevant information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or if no assigned asset IDs are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveDisposeAsset")]
        public IActionResult SaveDisposeAsset([FromBody] DisposeAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                request.CreatedBy = Guid.Parse(userId);

                response = _manageRepo.SaveDisposeAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveDisposeAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of customers.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of customers. If successful, the data will be included in the response.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerList")]
        public IActionResult GetCustomerList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _manageRepo.GetCustomerList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetCustomerList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Sell Asset
        /// <summary>
        /// Saves information about a sold asset.
        /// </summary>
        /// <param name="request">The details of the asset sale, including the customer ID, sale date, and assigned asset IDs.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation. 
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid or if no asset IDs are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveSellAsset")]
        public IActionResult SaveSellAsset([FromBody] SellAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.CustomerId <= 0 || request.SaleDate == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                response = _manageRepo.SaveSellAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveSellAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Lease Start Asset
        /// <summary>
        /// Saves information about an asset lease start.
        /// </summary>
        /// <param name="request">The details of the lease start, including the customer ID, customer location ID, and assigned asset IDs.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation. 
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the input values are invalid, such as if the customer ID or customer location ID is missing or if no asset IDs are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveLeaseStartAsset")]
        public IActionResult SaveLeaseStartAsset([FromBody] LeaseStartAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.CustomerId <= 0 || request.CustomerLocationId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _manageRepo.SaveLeaseStartAsset(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveLeaseStartAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves information to initiate a lease start process for a specified customer.
        /// </summary>
        /// <param name="CustomerId">The ID of the customer for whom the lease start information is being retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided customer ID is invalid (i.e., less than or equal to 0).
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no record is found for the given customer ID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AddLeaseStart")]
        public IActionResult AddLeaseStart(long CustomerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (CustomerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _manageRepo.AddLeaseStart(CustomerId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddLeaseStart - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Lease Return Asset
        /// <summary>
        /// Saves the information related to the return of leased assets.
        /// </summary>
        /// <param name="request">The details of the lease return, including asset IDs and other relevant information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is null or if no asset IDs are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveLeaseReturnAsset")]
        public IActionResult SaveLeaseReturnAsset([FromBody] LeaseReturnAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                request.CreatedBy = Guid.Parse(userId);

                response = _manageRepo.SaveLeaseReturnAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveLeaseReturnAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of assets that are due for lease return like list of BranchLocation,AssetLocation.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no lease return assets are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AddLeaseReturnAssetList")]
        public IActionResult AddLeaseReturnAssetList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _manageRepo.AddLeaseReturnAssetList();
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
                _logger.LogError($"ManageAssetController AddLeaseReturnAssetList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Lease Transfer Asset
        /// <summary>
        /// Retrieves a list of assets available for lease transfer like list of Customer,Employee.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no assets are available for lease transfer.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("AddLeaseTransferAsset")]
        public IActionResult AddLeaseTransferAsset()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _manageRepo.AddLeaseTransferAsset();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddLeaseTransferAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves the details of assets being transferred under a lease.
        /// </summary>
        /// <param name="request">The details of the lease transfer asset operation.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required information.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the saving process.
        /// </returns>
        [HttpPost]
        [Route("SaveLeaseTransferAsset")]
        public IActionResult SaveLeaseTransferAsset([FromBody] LeaseTransferAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.CustomerId <= 0 || request.SupervisorId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                response = _manageRepo.SaveLeaseTransferAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveLeaseTransferAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Reserve Asset
        /// <summary>
        /// Saves the details of assets being reserved.
        /// </summary>
        /// <param name="request">The details of the asset reservation operation.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required information.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the saving process.
        /// </returns>
        [HttpPost]
        [Route("SaveReserveAsset")]
        public IActionResult SaveReserveAsset([FromBody] ReserveAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ReserveTypeId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                else if (request.AssignAssetIds.Count() <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseEnterAtLeastOne + "AssignAssetId.";

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);

                request.CreatedBy = Guid.Parse(userId);

                response = _manageRepo.SaveReserveAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveReserveAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get list of ReserveType,CustomerRepresentative,CustomerLocation,Employee and AssetLocation.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of reserve assets or an appropriate error response.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the list.
        /// </returns>
        [HttpGet]
        [Route("AddReserveAssetList")]
        public IActionResult AddReserveAssetList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _manageRepo.AddReserveAssetList();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddReserveAssetList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #endregion

        #region Methods Of Edit Asset 
        /// <summary>
        /// Saves photos related to an asset.
        /// </summary>
        /// <param name="request">The <see cref="AssetPhotosViewModel"/> containing asset photos and related information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or the <c>AssignAssetId</c> is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpPost]
        [Route("SaveAssetPhotos")]
        public IActionResult SaveAssetPhotos([FromForm] AssetPhotosViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.AssignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                request.UpdatedBy = Guid.Parse(userId);
                response = _manageRepo.SaveAssetPhotos(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveAssetPhotos - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Deletes a specific asset photo based on its ID.
        /// </summary>
        /// <param name="assetPhotoId">The unique identifier of the asset photo to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the deletion operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the <c>assetPhotoId</c> is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpDelete]
        [Route("DeleteAssetPhoto")]
        public IActionResult DeleteAssetPhoto(Guid assetPhotoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assetPhotoId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.DeleteAssetPhoto(assetPhotoId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DeleteAssetPhoto - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the header details for editing a specific asset based on its assignment ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset assignment for which header details are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the header details of the asset.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the <c>assignAssetId</c> is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpGet]
        [Route("GetEditAssetHeaderDetails")]
        public IActionResult GetEditAssetHeaderDetails(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                }
                response = _manageRepo.GetEditAssetHeaderDetails(assignAssetId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController GetEditAssetHeaderDetails - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get all details of perticular asset based on assign asset id from database
        /// </summary>
        /// <param name="request">The request model containing the asset assignment ID and user ID for retrieving detailed information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the detailed information of the asset.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the <c>AssignAssetId</c> in the request is empty.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found for the provided <c>AssignAssetId</c>.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpPost]
        [Route("GetEditAssetDetailList")]
        public IActionResult GetEditAssetDetailList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;

                if (request.AssignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "AssignAssetId";

                    return StatusCode(response.Code, response);
                }

                var result = _manageRepo.GetEditAssetDetailList(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetEditAssetDetailList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get dropdown list like DocumentTypes data.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing a list of asset documents.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpGet]
        [Route("AddAssetDocument")]
        public IActionResult AddAssetDocument()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _manageRepo.AddAssetDocument();
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddAssetDocument - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get dropdown list like Vendors,Expense and AssignAssetName data.
        /// </summary>
        /// <param name="id">The unique identifier of the asset.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the expense details of the asset.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found for the given asset ID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpGet]
        [Route("AddAssetExpense")]
        public IActionResult AddAssetExpense(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _manageRepo.AddAssetExpense(id);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddAssetExpense - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the details of a specific asset expense for editing purposes.
        /// </summary>
        /// <param name="expenseId">The unique identifier of the expense to be edited.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the asset expense.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found for the given expense ID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpGet]
        [Route("EditAssetExpense")]
        public IActionResult EditAssetExpense(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _manageRepo.EditAssetExpense(expenseId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddAssetExpense - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves an asset document to the system.
        /// </summary>
        /// <param name="request">The <see cref="AssetDocumentViewModel"/> containing the details of the asset document to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpPost]
        [Route("SaveAssetDocument")]
        public IActionResult SaveAssetDocument([FromForm] AssetDocumentViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                _logger.LogInformation($"StartDate : {request.StartDate}");
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                response = _manageRepo.SaveAssetDocument(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveAssetDocument - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves an asset expense to the system.
        /// </summary>
        /// <param name="request">The <see cref="AssetExpenseViewModel"/> containing the details of the asset expense to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpPost]
        [Route("SaveAssetExpense")]
        public IActionResult SaveAssetExpense([FromBody] AssetExpenseViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                response = _manageRepo.SaveAssetExpense(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveAssetDocument - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Deletes an asset document based on the provided document ID.
        /// </summary>
        /// <param name="documentId">The ID of the document to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the delete operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the document ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpDelete]
        [Route("DeleteAssetDocument")]
        public IActionResult DeleteAssetDocument(Guid documentId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (documentId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.DeleteAssetDocument(documentId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DeleteAssetDocument - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Deletes an asset expense based on the provided expense ID.
        /// </summary>
        /// <param name="expenseId">The ID of the expense to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the outcome of the delete operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the expense ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpDelete]
        [Route("DeleteExpense")]
        public IActionResult DeleteExpense(Guid expenseId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (expenseId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.DeleteExpense(expenseId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DeleteAssetDocument - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Merge Asset
        /// <summary>
        /// Retrieves a list of merged asset details for editing based on the provided search request.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing search criteria and user ID.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the outcome of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided <paramref name="request"/> has an invalid <see cref="SearchRequestModel.AssignAssetId"/> (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpPost]
        [Route("GetEditMergedAssetList")]
        public IActionResult GetEditMergedAssetList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;

                if (request.AssignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "AssignAssetId";

                    return StatusCode(response.Code, response);
                }

                var result = _manageRepo.GetEditMergedAssetList(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetEditMergedAssetList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Get dropdown list like AssignAssetNo data.
        /// </summary>
        /// <param name="id">The ID of the asset to be merged.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the outcome of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided <paramref name="id"/> is an empty GUID.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found for the given asset ID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpGet]
        [Route("AddMergeAsset")]
        public IActionResult AddMergeAsset(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _manageRepo.AddMergeAsset(id);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddMergeAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Merges an asset with another asset, either as a parent or a child, based on the provided merge details.
        /// </summary>
        /// <param name="request">An instance of <see cref="SaveMergeAssetViewModel"/> containing details for the merge operation.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the outcome of the merge operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided <paramref name="request"/> is null or has invalid <see cref="SaveMergeAssetViewModel.AssignAssetId"/> or <see cref="SaveMergeAssetViewModel.AssignAssetIdMergeWith"/> (i.e., empty GUIDs).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during processing.
        /// </returns>
        [HttpPost]
        [Route("MergeAssetToParentOrChild")]
        public IActionResult MergeAssetToParentOrChild([FromBody] SaveMergeAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.AssignAssetId == Guid.Empty || request.AssignAssetIdMergeWith == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }

                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.MergedBy = Guid.Parse(userId);
                response = _manageRepo.MergeAssetToParentOrChild(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController MergeAssetToParentOrChild - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Unlinks a merged asset from its current association based on the provided details.
        /// </summary>
        /// <param name="request">An instance of <see cref="UnlinkAssetViewModel"/> containing the asset details to unlink.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the unlink operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if both <see cref="UnlinkAssetViewModel.AssignAssetId"/> and <see cref="UnlinkAssetViewModel.EditAssignAssetId"/> are empty GUIDs.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the unlink operation.
        /// </returns>
        [HttpPost]
        [Route("UnlinkMergedAsset")]
        public IActionResult UnlinkMergedAsset([FromBody] UnlinkAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request.AssignAssetId == Guid.Empty && request.EditAssignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var UpdatedBy = Guid.Parse(userId);
                response = _manageRepo.UnlinkMergedAsset(request, UpdatedBy);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController UnlinkMergedAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Updates the transaction details for an asset as a whole based on the provided information.
        /// </summary>
        /// <param name="request">An instance of <see cref="UpdateTransactAsAWholeViewModel"/> containing the details of the asset and transaction.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the update operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if <see cref="UpdateTransactAsAWholeViewModel.AssignAssetId"/> is an empty GUID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the update operation.
        /// </returns>
        [HttpPost]
        [Route("UpdateTransactAsAWhole")]
        public IActionResult UpdateTransactAsAWhole([FromBody] UpdateTransactAsAWholeViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request.AssignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var UpdatedBy = Guid.Parse(userId);
                response = _manageRepo.UpdateTransactAsAWhole(request, UpdatedBy);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController UpdateTransactAsAWhole - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves a list of documents associated with an asset that can be edited based on the provided search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing the search criteria and user information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpPost]
        [Route("GetEditAssetDocumentList")]
        public IActionResult GetEditAssetDocumentList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;
                var result = _manageRepo.GetEditAssetDocumentList(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetEditAssetDocumentList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of expenses associated with an asset that can be edited based on the provided search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing the search criteria and user information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpPost]
        [Route("GetEditAssetExpenseList")]
        public IActionResult GetEditAssetExpenseList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;
                var result = _manageRepo.GetEditAssetExpenseList(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetEditAssetDocumentList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of asset reservations that can be edited based on the provided search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing the search criteria and user information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpPost]
        [Route("GetEditAssetReservationList")]
        public IActionResult GetEditAssetReservationList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;
                var result = _manageRepo.GetEditAssetReservationList(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetEditAssetReservationList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves a list of asset history records that can be edited based on the provided search criteria.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing the search criteria, including the asset ID and user information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the required <see cref="SearchRequestModel.AssignAssetId"/> is not provided.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval operation.
        /// </returns>
        [HttpPost]
        [Route("GetEditAssetHistoryList")]
        public IActionResult GetEditAssetHistoryList([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Guid userId = Guid.Parse(_claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity));
                request.UserId = userId;

                if (request.AssignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "AssignAssetId";

                    return StatusCode(response.Code, response);
                }

                var result = _manageRepo.GetEditAssetHistoryList(request);
                if (result != null)
                {
                    response.Data = result.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController GetEditAssetHistoryList - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete
        /// <summary>
        /// Deletes an asset identified by the provided asset ID.
        /// </summary>
        /// <param name="id">The unique identifier of the asset to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the delete operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided asset ID is invalid or empty.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no asset is found with the provided ID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the delete operation.
        /// </returns>
        [HttpDelete]
        [Route("DeleteAsset")]
        public IActionResult DeleteAsset(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (string.IsNullOrEmpty(id.ToString()))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.DeleteAsset(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DeleteAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Retrieves the details for checking out an asset based on the provided asset assignment ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier for the asset assignment to be checked out.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided asset assignment ID is invalid or empty.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no asset is found with the provided assignment ID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("AddCheckOutAsset")]
        public IActionResult AddCheckOutAsset(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var result = _manageRepo.AddCheckOutAsset(assignAssetId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
                else
                {
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddCheckOutAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves the checkout details for an asset based on the provided checkout information.
        /// </summary>
        /// <param name="request">An instance of <see cref="CheckOutAssetViewModel"/> containing the checkout details, including asset ID and user information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request object is null or invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save operation.
        /// </returns>
        [HttpPost]
        [Route("SaveCheckOutAsset")]
        public IActionResult SaveCheckOutAsset([FromBody] CheckOutAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _manageRepo.SaveCheckOutAsset(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveCheckOutAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the details for checking in an asset based on the provided asset assignment ID like list of BranchLocation,Employee and AssetLocation.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier for the asset assignment to be checked in.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided asset assignment ID is invalid or empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("AddCheckInAsset")]
        public IActionResult AddCheckInAsset(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.AddCheckInAsset(assignAssetId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController AddCheckInAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Saves the check-in details for an asset.
        /// </summary>
        /// <param name="request">The <see cref="CheckInAssetViewModel"/> containing the check-in details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided request is null or invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("SaveCheckInAsset")]
        public IActionResult SaveCheckInAsset([FromBody] CheckInAssetViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                request.CreatedBy = Guid.Parse(userId);
                response = _manageRepo.SaveCheckInAsset(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController SaveCheckInAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region AddNewAsset
        /// <summary>
        /// Get list of Item Class based on Asset Category.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no record is found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("AddNewAsset")]
        public IActionResult AddNewAsset()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _manageRepo.AddNewAsset();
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
                _logger.LogError($"PurchaseOrderController AddAssignAssets - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AssetCategoryById Get ItemClass
        /// <summary>
        /// Retrieves a list of item classes based on the provided asset category ID.
        /// </summary>
        /// <param name="assetCategoryId">The unique identifier of the asset category.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assetCategoryId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("GetItemClassByAssetCategoryId")]
        public IActionResult GetItemClassByAssetCategoryId(Guid assetCategoryId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assetCategoryId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.GetItemClassList(assetCategoryId);

            }
            catch (Exception ex)
            {
                _logger.LogError($"PurchaseOrderController GetItemClassByAssetCategoryId - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region DetailTabStatusFilter
        /// <summary>
        /// Filters the detail tab status based on the provided assigned asset ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DetailTabStatusFilter")]
        public IActionResult DetailTabStatusFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.DetailTabStatusFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DetailTabStatusFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DetailTabCustomerFilter
        /// <summary>
        /// Filters the detail tab customer information based on the provided assigned asset ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DetailTabCustomerFilter")]
        public IActionResult DetailTabCustomerFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.DetailTabCustomerFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DetailTabCustomerFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DetailTabCustomerRepresenatativeFilter
        /// <summary>
        /// Filters the detail tab customer representative information based on the provided assigned asset ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DetailTabCustomerRepresenatativeFilter")]
        public IActionResult DetailTabCustomerRepresenatativeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.DetailTabCustomerRepresenatativeFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DetailTabCustomerRepresenatativeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DetailTabBranchLocationFilter
        /// <summary>
        /// Filters the detail tab branch location information based on the provided assigned asset ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DetailTabBranchLocationFilter")]
        public IActionResult DetailTabBranchLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.DetailTabBranchLocationFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DetailTabBranchLocationFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DetailTabAssetLocationFilter
        /// <summary>
        /// Filters the detail tab information based on the assigned asset ID and the user ID of the current user.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DetailTabAssetLocationFilter")]
        public IActionResult DetailTabAssetLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.DetailTabAssetLocationFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DetailTabAssetLocationFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DetailTabAssignedToFilter
        /// <summary>
        /// Filters the detail tab information based on the assigned asset ID and the user ID of the current user.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DetailTabAssignedToFilter")]
        public IActionResult DetailTabAssignedToFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.DetailTabAssignedToFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DetailTabAssignedToFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region DocumentTabFileTypeFilter
        /// <summary>
        /// Filters the document tab information based on the assigned asset ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DocumentTabFileTypeFilter")]
        public IActionResult DocumentTabFileTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.DocumentTabFileTypeFilter(assignAssetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DocumentTabFileTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DocumentTabFileNameFilter
        /// <summary>
        /// Filters the document tab information based on the assigned asset ID and file name.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DocumentTabFileNameFilter")]
        public IActionResult DocumentTabFileNameFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.DocumentTabFileNameFilter(assignAssetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DocumentTabFileNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DocumentTabDocumentTypeFilter
        /// <summary>
        /// Filters the document tab information based on the assigned asset ID and document type.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DocumentTabDocumentTypeFilter")]
        public IActionResult DocumentTabDocumentTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.DocumentTabDocumentTypeFilter(assignAssetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DocumentTabDocumentTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DocumentTabAddedByFilter
        /// <summary>
        /// Filters the document tab information based on the assigned asset ID and the user who added the document.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("DocumentTabAddedByFilter")]
        public IActionResult DocumentTabAddedByFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.DocumentTabAddedByFilter(assignAssetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController DocumentTabAddedByFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ReserveTabReserveTypeFilter
        /// <summary>
        /// Filters the reservation tab information based on the assigned asset ID and the reserve type.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ReserveTabReserveTypeFilter")]
        public IActionResult ReserveTabReserveTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.ReserveTabReserveTypeFilter(assignAssetId,Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ReserveTabReserveTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ReserveTabCustomerFilter
        /// <summary>
        /// Filters reservation tab information based on the assigned asset ID and the customer.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ReserveTabCustomerFilter")]
        public IActionResult ReserveTabCustomerFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.ReserveTabCustomerFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ReserveTabCustomerFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ReserveTabCustomerRepresentativeFilter
        /// <summary>
        /// Filters reservation tab information based on the assigned asset ID and the customer representative.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ReserveTabCustomerRepresentativeFilter")]
        public IActionResult ReserveTabCustomerRepresentativeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.ReserveTabCustomerRepresentativeFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ReserveTabCustomerRepresentativeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ReserveTabBranchLocationFilter
        /// <summary>
        /// Filters reservation tab information based on the assigned asset ID and branch location.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ReserveTabBranchLocationFilter")]
        public IActionResult ReserveTabBranchLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.ReserveTabBranchLocationFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ReserveTabBranchLocationFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ReserveTabAssetLocationFilter
        /// <summary>
        /// Filters reservation tab information based on the assigned asset ID and asset location.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ReserveTabAssetLocationFilter")]
        public IActionResult ReserveTabAssetLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.ReserveTabAssetLocationFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ReserveTabAssetLocationFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ReserveTabAssignedToFilter
        /// <summary>
        /// Filters reservation tab information based on the assigned asset ID and assigned person.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ReserveTabAssignedToFilter")]
        public IActionResult ReserveTabAssignedToFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.ReserveTabAssignedToFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ReserveTabAssignedToFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region ExpenseTabExpenseTypeFilter
        /// <summary>
        /// Filters expense tab information based on the assigned asset ID and expense type.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ExpenseTabExpenseTypeFilter")]
        public IActionResult ExpenseTabExpenseTypeFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.ExpenseTabExpenseTypeFilter(assignAssetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ExpenseTabExpenseTypeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ExpenseTabVendorNameFilter
        /// <summary>
        /// Filters expense tab information based on the assigned asset ID and vendor name.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ExpenseTabVendorNameFilter")]
        public IActionResult ExpenseTabVendorNameFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.ExpenseTabVendorNameFilter(assignAssetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ExpenseTabVendorNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ExpenseTabSourceFilter
        /// <summary>
        /// Filters expense tab information based on the assigned asset ID and source.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("ExpenseTabSourceFilter")]
        public IActionResult ExpenseTabSourceFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _manageRepo.ExpenseTabSourceFilter(assignAssetId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController ExpenseTabSourceFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region HistoryTabEventFilter
        /// <summary>
        /// Filters history tab information based on the assigned asset ID and event details.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("HistoryTabEventFilter")]
        public IActionResult HistoryTabEventFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.HistoryTabEventFilter(assignAssetId,Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController HistoryTabEventFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region HistoryTabAssignedToFilter
        /// <summary>
        /// Filters history tab information based on the assigned asset ID and assigned user details.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("HistoryTabAssignedToFilter")]
        public IActionResult HistoryTabAssignedToFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.HistoryTabAssignedToFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController HistoryTabAssignedToFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region HistoryTabAssetLocationFilter
        /// <summary>
        /// Filters history tab information based on the asset location associated with the given assigned asset ID and user details.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("HistoryTabAssetLocationFilter")]
        public IActionResult HistoryTabAssetLocationFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.HistoryTabAssetLocationFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController HistoryTabAssetLocationFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region HistoryTabStatusFilter
        /// <summary>
        /// Filters history tab information based on the status associated with the given assigned asset ID and user details.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("HistoryTabStatusFilter")]
        public IActionResult HistoryTabStatusFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.HistoryTabStatusFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController HistoryTabStatusFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region HistoryTabActionByFilter
        /// <summary>
        /// Filters history tab information based on actions performed by the user associated with the given assigned asset ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("HistoryTabActionByFilter")]
        public IActionResult HistoryTabActionByFilter(Guid assignAssetId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.HistoryTabActionByFilter(assignAssetId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController HistoryTabActionByFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region IncomeTabFilter
        /// <summary>
        /// Filters income tab information based on the specified field and assigned asset ID.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <param name="fieldName">The name of the field to filter by.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> representing the outcome of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided assignAssetId is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("IncomeTabFilter")]
        public IActionResult IncomeTabFilter(Guid assignAssetId,string fieldName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.IncomeTabFilter(assignAssetId, fieldName);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ManageAssetController IncomeTabFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the appri=oved or reject status of an item code based on the provided request.
        /// </summary>
        /// <param name="request">An instance of <see cref="ApproveRejectViewModel"/> containing the details for changing the approval status.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required fields.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdSList == null || request.IdSList.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _manageRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ManageAssetController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
