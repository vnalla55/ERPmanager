using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Rogue.API.Helpers;
using Rogue.API.Repository;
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
    public class UnitOfMeasureController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<UnitOfMeasureController> _logger;
        private readonly IUnitOfMeasureRepo _unitOfMeasureRepo;
        private readonly IClaimsHelper _claimsHelper;

        public UnitOfMeasureController(ILogger<UnitOfMeasureController> logger, IUnitOfMeasureRepo unitOfMeasureRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _unitOfMeasureRepo = unitOfMeasureRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region GetAllUnitOfMeasure

        [HttpPost]
        [Route("GetAllUnitOfMeasure")]
        public IActionResult GetAllUnitOfMeasure([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                response = _unitOfMeasureRepo.GetAllUnitOfMeasure(request);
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

                _logger.LogError($"UnitOfMeasureController GetAllUnitOfMeasure - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Save & Update

        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] UnitOfMeasureMasterViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.UnitOfMeasureName) || request.MeasureTypeId == Guid.Empty || request.BaseUnitOfMeasureId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.UnitOfMeasureId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                }
                response = _unitOfMeasureRepo.SaveUnitOfMeasure(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit => GetById

        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (unitOfMeasureId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _unitOfMeasureRepo.GetUnitOfMeasure(unitOfMeasureId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Delete

        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (unitOfMeasureId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _unitOfMeasureRepo.DeleteUnitOfMeasure(unitOfMeasureId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _unitOfMeasureRepo.Add();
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
                _logger.LogError($"UnitOfMeasureController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region FillUnitOfMeasure
        [HttpGet]
        [Route("FillUnitOfMeasure")]
        public IActionResult FillUnitOfMeasure(Guid baseUnitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _unitOfMeasureRepo.FillUnitOfMeasure(baseUnitOfMeasureId);
                if (result == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    response.Data = result.Data;
                }
                else
                {
                    response.Data = result.Data;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"UnitOfMeasureController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetUOMDetails

        [HttpGet]
        [Route("GetUOMDetails")]
        public IActionResult GetUOMDetails(Guid unitOfMeasureId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (unitOfMeasureId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _unitOfMeasureRepo.GetUOMDetails(unitOfMeasureId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"UnitOfMeasureController GetUOMDetails - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

    }
}
