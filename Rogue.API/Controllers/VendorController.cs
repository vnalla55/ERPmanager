using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class VendorController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<BillableController> _logger;
        private readonly IVendorRepo _vendorRepo;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IVendorClaimHelper _vendorClaimHelper;
        private readonly IHostEnvironment _hostEnvironment;

        public VendorController(ILogger<BillableController> logger, IVendorRepo vendorRepo, IClaimsHelper claimsHelper, IHostEnvironment hostEnvironment, IVendorClaimHelper vendorClaimHelper)
        {
            _logger = logger;
            _vendorRepo = vendorRepo;
            _claimsHelper = claimsHelper;
            _hostEnvironment = hostEnvironment;
            _vendorClaimHelper = vendorClaimHelper;
        }
        #endregion

        #region Get VendorDetail For ItemPriceCostInfo
        /// <summary>
        /// Retrieves vendor details for item price and cost information based on the provided vendor ID.
        /// </summary>
        /// <param name="Id">The ID of the vendor to retrieve details for.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the vendor details if successful.
        /// - A 400 status code if the provided vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorDetailForItemPriceCostInfo")]
        public IActionResult GetVendorDetailForItemPriceCostInfo(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorDetailForItemPriceCostInfo(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorDetailForItemPriceCostInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendors
        /// <summary>
        /// Retrieves a list of vendors based on the search criteria provided in the request.
        /// </summary>
        /// <param name="request">The search criteria for retrieving vendors.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the vendor list if successful.
        /// - A 404 status code if no vendors are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetVendors")]
        public IActionResult GetVendors([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _vendorRepo.GetVendors(request);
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

                _logger.LogError($"VendorController GetVendors - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Edit => GetById
        /// <summary>
        /// Retrieves details for a specific vendor based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the vendor to retrieve.</param>
        /// <param name="IsShowVendorPortal">Optional parameter to indicate if the vendor portal view should be shown (default is false).</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the vendor details if successful.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(long Id, bool IsShowVendorPortal = false)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendor(Id, IsShowVendorPortal);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save
        /// <summary>
        /// Saves or updates vendor details based on the provided information.
        /// </summary>
        /// <param name="request">The vendor details to save or update. The request should be provided as multipart/form-data.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the operation is successful.
        /// - A 400 status code if the provided input is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Save([FromForm] VendorMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                request.VendorTypes = JsonConvert.DeserializeObject<List<string>>(request.StrVendorTypes.ToString());
                if (request.IsAccessVendorPannel && !request.Email.IsValidEmail())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please enter valid email address.";

                    return StatusCode(response.Code, response);
                }
                if (request == null || string.IsNullOrEmpty(request.VendorID) || string.IsNullOrEmpty(request.VendorName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (request.Id <= 0 && string.IsNullOrEmpty(request.Password))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = "Please enter Password.";

                    return StatusCode(response.Code, response);
                }
                if (!string.IsNullOrEmpty(request.Phone1) && !request.Phone1.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);

                }
                if (!string.IsNullOrEmpty(request.Phone2) && !request.Phone2.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);

                }
                if (!request.IsShowVendorPortal) //User Not Found In Vendor Portal Case in Claim
                {
                    var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                    if (request.Id > 0)
                    {
                        request.UpdatedBy = Guid.Parse(userId);
                        request.UpdatedDate = DateTime.UtcNow;
                    }
                    else
                    {
                        request.CreatedBy = Guid.Parse(userId);
                        request.CreatedDate = DateTime.UtcNow;
                    }
                    var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                    var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                    string changesMadeby = firstName + ' ' + lastName;
                    response =await _vendorRepo.SaveVendor(request, changesMadeby);
                }
                else
                {
                    var userId = _claimsHelper.GetUserIdFromClaims(User?.Identity as ClaimsIdentity);
                    if (userId != null)
                    {
                        request.CreatedBy = Guid.Parse(userId);
                        request.CreatedDate = DateTime.UtcNow;
                    }
                    response =await _vendorRepo.SaveVendor(request, "");
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Retrieves data required to add a new vendor.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the vendor data if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddVendor")]
        public IActionResult AddVendor()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.AddVendor();
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorController AddVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add Vendor Contact
        /// <summary>
        /// Retrieves data required to add a new vendor contact.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the vendor contact data if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddVendorContact")]
        public IActionResult AddVendorContact()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.AddVendorContact();
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorController AddVendorContact - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Updates the approved or reject status of a vendor based on the provided request.
        /// </summary>
        /// <param name="request">The request containing vendor approval information, including ID, approval status, and optional rejection reason.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the approval status change if successful.
        /// - A 400 status code if the input values are invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(VendorApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.IdsLst == null || request.IdsLst.Count <= 0 || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _vendorRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillRolesForListing
        /// <summary>
        /// Retrieves a list of vendor types.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor types if successful.
        /// - A 404 status code if no vendor types are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("FillVendorTypes")]
        public IActionResult FillVendorTypes()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _vendorRepo.FillVendorTypes();
                if (result != null)
                {
                    response.Data = result;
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
                _logger.LogError($"VendorController FillVendorTypes - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete Vendor
        /// <summary>
        /// Deletes a vendor based on the provided ID.
        /// </summary>
        /// <param name="Id">The ID of the vendor to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the vendor is successfully deleted.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.DeleteVendor(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        [HttpPost]
        [Route("AllDelete")]
        public IActionResult AllDelete([FromBody] List<long> vidS)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (!vidS.Any())
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.DeleteAllVendor(vidS);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UserController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Download Document
        /// <summary>
        /// Downloads a document associated with a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose document is to be downloaded.</param>
        /// <param name="documentMappingId">The ID of the document mapping to identify the document.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the file path of the document if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("DownloadDocument")]
        public ActionResult DownloadDocument(long vendorId, Guid documentMappingId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorDocumentMappingviewModel = _vendorRepo.GetDocument(vendorId, documentMappingId);
                if (vendorDocumentMappingviewModel != null)
                {
                    string path = $"{ vendorDocumentMappingviewModel.ImageFullPath }";
                    var filePath = _hostEnvironment.ContentRootPath.ToString() + path;
                    response.Data = filePath;
                }
                else
                {
                    response.Data = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorController DownloadDocument - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add Vendor Item
        /// <summary>
        /// Adds a new vendor item.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the result of the operation if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddVendorItem")]
        public IActionResult AddVendorItem()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.AddVendorItem();
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorController AddNewVendor - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Vendor ItemDetail
        /// <summary>
        /// Retrieves the details of a vendor item based on the provided item code ID.
        /// </summary>
        /// <param name="itemCodeID">The ID of the item to retrieve details for.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the item details if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorItemDetail")]
        public IActionResult GetVendorItemDetail(Guid itemCodeID)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var vendorId = _vendorClaimHelper.GetVendorIdFromClaims(User.Identity as ClaimsIdentity);
                response = _vendorRepo.GetVendorItemDetail(itemCodeID, vendorId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"VendorController GetVendorItemDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Export Vender Contacts 
        /// <summary>
        /// Exports the contacts for a specific vendor based on the provided vendor ID.
        /// </summary>
        /// <param name="Id">The ID of the vendor whose contacts are to be exported.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the vendor contacts details if successful.
        /// - A 400 status code if the provided vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("ExportVendorContacts")]
        public IActionResult ExportVendorContacts(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorContactsdetails(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"VendorController ExportVendorContacts - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddItemUOM
        /// <summary>
        /// Retrieves the Unit of Measure (UOM) details for items associated with a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose item UOM details are to be retrieved. This parameter is optional.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the UOM details if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddItemUOM")]
        public IActionResult AddItemUOM(long? vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _vendorRepo.AddItemPriceCostInfo(vendorId);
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
                _logger.LogError($"VendorController AddItemUOM - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region SaveItemUOM
        /// <summary>
        /// Saves the Unit of Measure (UOM) details for items associated with a vendor.
        /// </summary>
        /// <param name="request">The details of the UOM to be saved, including vendor ID, item code ID, and UOM information.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the UOM details are successfully saved.
        /// - A 400 status code if the provided request data is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveItemUOM")]
        public IActionResult SaveItemUOM([FromBody] ItemUOMFromVendorViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.VendorId <= 0 || request.ItemCodeId == Guid.Empty || request.UOMforCustomerAndVendorId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _vendorRepo.SaveItemPriceCostInfo(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController SaveItemUOM - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region AddItemTax
        /// <summary>
        /// Retrieves the item tax rate details for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose item tax details are to be retrieved. This parameter is optional.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the item tax details if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddItemTax")]
        public IActionResult AddItemTax(long? vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _vendorRepo.AddItemTaxRateDetail(vendorId);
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
                _logger.LogError($"VendorController AddItemUOM - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region SaveItemTax
        /// <summary>
        /// Saves the tax details for an item associated with a vendor.
        /// </summary>
        /// <param name="request">The details of the tax to be saved, including item code ID and tax ID.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the tax details are successfully saved.
        /// - A 400 status code if the provided request data is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("SaveItemTax")]
        public IActionResult SaveItemTax([FromBody] VendorItemTaxDetailsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ItemCodeId == Guid.Empty || request.TaxId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _vendorRepo.SaveItemTaxRateDetail(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController SaveItemUOM - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetVendorItemUOMs
        /// <summary>
        /// Retrieves a list of Unit of Measure (UOM) details for items associated with a vendor based on the search criteria.
        /// </summary>
        /// <param name="request">The search criteria for retrieving UOM details, encapsulated in a <see cref="SearchRequestModel"/>.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of UOM details if successful.
        /// - A 404 status code if no records are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetVendorItemUOMs")]
        public IActionResult GetVendorItemUOMs([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetVendorItemUOMs(request);
                if (response != null)
                {
                    response.Data = response.Data;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorItemUOMs - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Vendor Basic Info
        /// <summary>
        /// Retrieves basic information for a vendor based on the provided vendor ID.
        /// </summary>
        /// <param name="Id">The ID of the vendor whose basic information is to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the vendor's basic information if successful.
        /// - A 400 status code if the provided vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorBasicInfo")]
        public IActionResult GetVendorBasicInfo(long Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorBasicInfo(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorBasicInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorItemPriceCostInfo
        /// <summary>
        /// Retrieves the price and cost information for a specific vendor item based on the provided ID.
        /// </summary>
        /// <param name="priceCostInfoId">The ID of the price and cost information to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the price and cost information if successful.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorItemPriceCostInfo")]
        public IActionResult GetVendorItemPriceCostInfo(long priceCostInfoId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (priceCostInfoId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorItemPriceCostInfo(priceCostInfoId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorBasicInfo - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetVendorFinancialSetting
        /// <summary>
        /// Retrieves the financial settings for a vendor based on the specified payment cycle ID.
        /// </summary>
        /// <param name="paymentCycleId">The ID of the payment cycle for which the financial settings are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the financial settings if successful.
        /// - A 400 status code if the provided payment cycle ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorFinancialSetting")]
        public IActionResult GetVendorFinancialSetting(Guid paymentCycleId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (paymentCycleId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorFinancialSetting(paymentCycleId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorFinancialSetting - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region Get Vendor PO Invoices
        /// <summary>
        /// Retrieves purchase order invoices for a vendor based on the specified search criteria.
        /// </summary>
        /// <param name="request">The search criteria used to filter the purchase order invoices.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of purchase order invoices if successful.
        /// - A 404 status code if no purchase order invoices are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpPost]
        [Route("GetVendorPOInvoices")]
        public IActionResult GetVendorPOInvoices([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _vendorRepo.GetVendorPOInvoices(request);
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

                _logger.LogError($"VendorController GetVendorPOInvoices - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// Deletes a vendor tax rate based on the specified tax rate ID.
        /// </summary>
        /// <param name="Id">The ID of the tax rate to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the tax rate is successfully deleted.
        /// - A 400 status code if the provided ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpDelete]
        [Route("DeleteVendorTaxRate")]
        public IActionResult DeleteVendorTaxRate(Guid Id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (Id == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.DeleteVendorTaxRate(Id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"HolidayController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region AddUOMSetting
        /// <summary>
        /// Retrieves the Unit of Measure (UOM) settings for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The optional ID of the vendor for which to retrieve UOM settings. If null, default settings may be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the UOM settings if successful.
        /// - A 404 status code if no UOM settings are found.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("AddUOMSetting")]
        public IActionResult AddUOMSetting(long? vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _vendorRepo.AddUOMSetting(vendorId);
                if (result != null)
                {
                    response.Data = result;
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
                _logger.LogError($"VendorController AddUOMSetting - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllCity
        /// <summary>
        /// Retrieves a list of all cities.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of cities if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAllCity")]
        public IActionResult GetAllCity()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetAllCity();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetAllCity - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllState
        /// <summary>
        /// Retrieves a list of all states.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of states if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAllState")]
        public IActionResult GetAllState()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetAllState();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetAllState - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllVendorNameList
        /// <summary>
        /// Retrieves a list of all vendor names.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor names if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAllVendorNameList")]
        public IActionResult GetAllVendorNameList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetAllVendorNameList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetAllVendorNameList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllVendorIDList
        /// <summary>
        /// Retrieves a list of all vendor IDs.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor IDs if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAllVendorIDList")]
        public IActionResult GetAllVendorIDList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetAllVendorIDList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetAllVendorIDList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllVendorClassTypeList
        /// <summary>
        /// Retrieves a list of all vendor class types.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor class types if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAllVendorClassTypeList")]
        public IActionResult GetAllVendorClassTypeList()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetAllVendorClassTypeList();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetAllVendorClassTypeList - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllPaymentCycle
        /// <summary>
        /// Retrieves a list of all payment cycles.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of payment cycles if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAllPaymentCycle")]
        public IActionResult GetAllPaymentCycle()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetAllPaymentCycle();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetAllPaymentCycle - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetAllJTOrderBy
        /// <summary>
        /// Retrieves a list of all JT order-by options.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of JT order-by options if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetAllJTOrderBy")]
        public IActionResult GetAllJTOrderBy()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetAllJTOrderBy();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetAllJTOrderBy - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        /// <summary>
        /// Retrieves a list of terms.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of terms if successful.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetTerms")]
        public IActionResult GetTerms()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _vendorRepo.GetTerms();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetTerms - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Admin Panel Vendor Item Rates Grid Filter

        #region GetVendorItemsItemCodeFilter
        /// <summary>
        /// Retrieves a list of vendor items filtered by item code for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose items are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor items if successful.
        /// - A 400 status code if the vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorItemsItemCodeFilter")]
        public IActionResult GetVendorItemsItemCodeFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorItemsItemCodeFilter(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorItemsItemCodeFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorItemsItemDescriptionFilter
        /// <summary>
        /// Retrieves a list of vendor items filtered by item description for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose items are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor items if successful.
        /// - A 400 status code if the vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorItemsItemDescriptionFilter")]
        public IActionResult GetVendorItemsItemDescriptionFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorItemsItemDescriptionFilter(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorItemsItemDescriptionFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorItemsItemCategoryFilter
        /// <summary>
        /// Retrieves a list of vendor items filtered by item category for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose items are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor items if successful.
        /// - A 400 status code if the vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorItemsItemCategoryFilter")]
        public IActionResult GetVendorItemsItemCategoryFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorItemsItemCategoryFilter(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorItemsItemCategoryFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorItemsItemClassFilter
        /// <summary>
        /// Retrieves a list of vendor items filtered by item class for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose items are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor items if successful.
        /// - A 400 status code if the vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorItemsItemClassFilter")]
        public IActionResult GetVendorItemsItemClassFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorItemsItemClassFilter(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorItemsItemClassFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorItemsUOMFilter
        /// <summary>
        /// Retrieves a list of vendor items filtered by unit of measure (UOM) for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose items are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor items if successful.
        /// - A 400 status code if the vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorItemsUOMFilter")]
        public IActionResult GetVendorItemsUOMFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorItemsUOMFilter(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorItemsItemDescriptionFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #endregion

        #region Admin Panel Vendor Bills Grid Filter


        #region GetVendorBillsPONumberFilter
        /// <summary>
        /// Retrieves a list of vendor bills filtered by purchase order number for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose bills are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor bills if successful.
        /// - A 400 status code if the vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorBillsPONumberFilter")]
        public IActionResult GetVendorBillsPONumberFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorBillsPONumberFilter(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorBillsPONumberFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorBillsBillNoFilter
        /// <summary>
        /// Retrieves a list of vendor bills filtered by bill number for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose bills are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor bills if successful.
        /// - A 400 status code if the vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorBillsBillNoFilter")]
        public IActionResult GetVendorBillsBillNoFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorBillsBillNoFilter(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorBillsBillNoFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetVendorBillsPaymentMethodFilter
        /// <summary>
        /// Retrieves a list of vendor bills filtered by payment method for a specific vendor.
        /// </summary>
        /// <param name="vendorId">The ID of the vendor whose bills are to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code with the list of vendor bills if successful.
        /// - A 400 status code if the vendor ID is invalid.
        /// - A 500 status code if an internal error occurs.
        /// </returns>
        [HttpGet]
        [Route("GetVendorBillsPaymentMethodFilter")]
        public IActionResult GetVendorBillsPaymentMethodFilter(long vendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (vendorId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _vendorRepo.GetVendorBillsPaymentMethodFilter(vendorId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController GetVendorBillsPaymentMethodFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #endregion

        #region ImportExcelSave
        /// <summary>
        /// Imports and saves a list of cutomer price from an Excel file.
        /// </summary>
        /// <param name="request">A list of <see cref="CustomerPriceSheetDetailListViewModel"/> representing the holidays to be imported and saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the import operation.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the import process.
        /// </returns>
        [HttpPost]
        [Route("ImportExcelSave")]
        public IActionResult ImportExcelSave([FromBody] List<VendorListViewModel> request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _vendorRepo.ImportExcelSave(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"VendorController ImportExcelSave - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion
    }
}
