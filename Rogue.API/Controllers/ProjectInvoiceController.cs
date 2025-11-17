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
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectInvoiceController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ProjectInvoiceController> _logger;
        private readonly IProjectInvoiceRepo _projectInvoiceRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ProjectInvoiceController(ILogger<ProjectInvoiceController> logger, IProjectInvoiceRepo projectInvoiceRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _projectInvoiceRepo = projectInvoiceRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Add Project Invoice
        /// <summary>
        /// Get basic details for create new project invoice and drop down list data like Terms,JobTicketNo and DiscountType. 
        /// </summary>
        /// <param name="request">An object containing the details of the project invoice to be added.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or the ProjectId is empty.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no record is found after attempting to add the project invoice.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the invoice addition process.
        /// </returns>
        [HttpPost]
        [Route("AddProjectInvoice")]
        public IActionResult AddProjectInvoice([FromBody] AddProjectInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //TODO : Add More Validation According to Design
                if (request == null || request.ProjectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _projectInvoiceRepo.AddProjectInvoice(request);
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectInvoiceController AddProjectInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save Project Invoice
        /// <summary>
        /// Saves a project invoice based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the details of the project invoice to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null or contains invalid values.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if no invoice details are provided.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the invoice saving process.
        /// </returns>
        [HttpPost]
        [Route("SaveProjectInvoice")]
        public async Task<IActionResult> SaveProjectInvoice([FromBody] ProjectInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ProjectId == Guid.Empty || request.CustomerId <= 0 || request.TermId == Guid.Empty || CommonMethods.ExtractNumbers(request.InvoiceNo) <= 0 || request.InvoiceDate == null || request.InvoiceDate == DateTime.MinValue ||
                    request.DueDate == null || request.DueDate == DateTime.MinValue)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (request.ProjectInvoiceDetailViewModels == null || request.ProjectInvoiceDetailViewModels.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = $"{CommonString.PleaseEnterAtLeastOne} Detail !";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = await _projectInvoiceRepo.SaveProjectInvoice(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectInvoiceController SaveProjectInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region AddInvoiceDetail
        /// <summary>
        /// Get basic details for create new project invoice based on project and project invoice type like based on bid class or based on bid item.
        /// </summary>
        /// <param name="request">An object containing the details of the invoice to be added.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null, the ProjectId is empty, or no JobTicketIds are provided.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no record is found after attempting to add the invoice details.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the invoice detail addition process.
        /// </returns>
        [HttpPost]
        [Route("AddInvoiceDetail")]
        public IActionResult AddInvoiceDetail([FromBody] AddInvoiceDetailRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ProjectId == Guid.Empty || request.JobTicketIds == null || request.JobTicketIds.Count == 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var result = _projectInvoiceRepo.AddInvoiceDetail(request);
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
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectInvoiceController AddInvoiceDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region GetPriceAndTax
        /// <summary>
        /// Retrieves the price and tax information for a given project and bid class or item.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="bidClassOrItemId">The unique identifier of the bid class or item.</param>
        /// <param name="noOfJobticketCount">The number of job tickets associated with the request.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the price and tax details.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty or the bidClassOrItemId is null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetPriceAndTax")]
        public IActionResult GetPriceAndTax(Guid projectId, Guid bidClassOrItemId, int noOfJobticketCount)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || bidClassOrItemId == null)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectInvoiceRepo.GetPriceAndTax(projectId, bidClassOrItemId, noOfJobticketCount);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectInvoiceController GetPriceAndTax - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// Retrieves a combined and generated invoice by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the invoice to retrieve.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the invoice data.
        /// <br/>Returns <see cref="HttpStatusCode.BadRequest"/> if the provided ID is empty or invalid.
        /// <br/>Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// <br/>On successful retrieval, returns the status code of <see cref="HttpStatusCode.OK"/> with the invoice data in the response.
        /// </returns>
        [HttpGet]
        [Route("GetByIdCombineAndGenerateInvoice")]
        public IActionResult GetByIdCombineAndGenerateInvoice(Guid id)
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
                response = _projectInvoiceRepo.GetByIdCombineAndGenerateInvoice(id);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"JobTicketController GetByIdCombineAndGenerateInvoice - {ex}");
            }
            return StatusCode(response.Code, response);
        }
    }
}
