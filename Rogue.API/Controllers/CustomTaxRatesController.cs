using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Net;
using System.Security.Claims;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class CustomTaxRatesController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<CustomTaxRatesController> _logger;
        private readonly ICustomTaxRatesRepo _customTaxRatesRepo;
        private readonly IClaimsHelper _claimsHelper;

        public CustomTaxRatesController(ILogger<CustomTaxRatesController> logger, ICustomTaxRatesRepo customTaxRatesRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _customTaxRatesRepo = customTaxRatesRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllCustomTaxRates

        /// <summary>
        /// Get all custom tax rate from database
        /// </summary>
        /// <param name="request"><see cref="SearchRequestModel"/>Search request model include like pagination,filter,sort etc.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code and response with all custom tax rate if found.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// </returns>
        [HttpPost]
        [Route("GetAllCustomTaxRates")]
        public IActionResult GetAllCustomTaxRates([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customTaxRatesRepo.GetAllCustomTaxRates(request);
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

                _logger.LogError($"CustomTaxRatesController GetAllCustomTaxRates - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        /// <summary>
        /// Insert or update custom tax rate in database.
        /// </summary>
        /// <param name="request"><see cref="CustomTaxRatesViewModel"/>The CustomTaxRate model.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if invalid input values response with bad request.
        /// - A 200 status code and response with insert or update account detail type message.
        /// - A 404 status code with a message if no records are found.
        /// - A 500 status code with an error message if an exception occurs.
        /// - A 208 status code if custom tax rate already exist.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] CustomTaxRatesViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.CustomTaxName) || request.StateAgencyId == Guid.Empty || request.TaxPercentage <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.Id != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _customTaxRatesRepo.SaveCustomTaxRates(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomTaxRatesController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        /// <summary>
        /// Get custom tax rate by perticular custom tax rate id from database.
        /// </summary>
        /// <param name="id">The CustomTaxRate identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid/wrong.
        /// - A 200 status code if the retrieval is successful, with the custom tax rate data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid id)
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
                response = _customTaxRatesRepo.GetCustomTaxRates(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomTaxRatesController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Add

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _customTaxRatesRepo.Add();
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
                _logger.LogError($"CustomTaxRatesController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Delete

        /// <summary>
        /// Delete custom tax rate by perticular custom tax rate id from database.
        /// </summary>
        /// <param name="id">The CustomTaxRate identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 404 status code if the ID is invalid.
        /// - A 200 status code if the deletion is successful.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid id)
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
                response = _customTaxRatesRepo.DeleteCustomTaxRates(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomTaxRatesController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillCustomTaxRatesName

        /// <summary>
        /// Get all customer tax rate list
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 400 status code if the ID is empty guid.
        /// - A 200 status code if the retrieval is successful, with  customer tax rate dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("FillCustomTaxRatesName")]
        public IActionResult FillCustomTaxRatesName()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customTaxRatesRepo.FillCustomTaxRatesName();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomTaxRatesController FillCustomTaxRatesName - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        /// <summary>
        /// Get custom tax rate percentage by perticular custom tax rate id from database.
        /// </summary>
        /// <param name="id">The CustomTaxRate identifier.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 404 status code if the ID is invalid/wrong.
        /// - A 200 status code if the retrieval is successful, with the custom tax rate percentage data in the response.
        /// - A 500 status code if an exception occurs.
        /// </returns>
        [HttpGet]
        [Route("CustomTaxRates")]
        public IActionResult CustomTaxRates(Guid id)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customTaxRatesRepo.CustomTaxRates(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomTaxRatesController FillCustomTaxRatesName - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region CustomTaxNameFilter

        /// <summary>
        /// This is use for grid column custom tax name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with custom tax name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("CustomTaxNameFilter")]
        public IActionResult CustomTaxNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customTaxRatesRepo.CustomTaxNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomTaxRatesController CustomTaxNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region StateAgencyNameFilter

        /// <summary>
        /// This is use for grid column state agency name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with state agency name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("StateAgencyNameFilter")]
        public IActionResult StateAgencyNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customTaxRatesRepo.StateAgencyNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomTaxRatesController StateAgencyNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region TaxDepartmentNameFilter

        /// <summary>
        /// This is use for grid column tax department name dropdown filter
        /// </summary>
        /// <returns> 
        /// An <see cref="ApiResponseModel"/> containing:
        /// - A 200 status code if the retrieval is successful, with tax department name dropdown list in the response.
        /// - A 500 status code if an exception occurs.
        /// - A 404 status code if the data not found.
        /// </returns>
        [HttpGet]
        [Route("TaxDepartmentNameFilter")]
        public IActionResult TaxDepartmentNameFilter()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _customTaxRatesRepo.TaxDepartmentNameFilter();
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomTaxRatesController TaxDepartmentNameFilter - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
    }
}
