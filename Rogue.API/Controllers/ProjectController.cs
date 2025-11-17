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
using System.Threading.Tasks;

namespace Rogue.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectController : ControllerBase
    {
        #region Global Variables & Constructor With Depedency Injection
        private readonly ILogger<ProjectController> _logger;
        private readonly IProjectRepo _projectRepo;
        private readonly IClaimsHelper _claimsHelper;

        public ProjectController(ILogger<ProjectController> logger, IProjectRepo projectRepo, IClaimsHelper claimsHelper)
        {
            _logger = logger;
            _projectRepo = projectRepo;
            _claimsHelper = claimsHelper;
        }
        #endregion

        #region Get Projects
        /// <summary>
        /// Retrieves all projects based on the provided search criteria.
        /// </summary>
        /// <param name="request">An object containing the search criteria for retrieving projects.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of projects that match the search criteria.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no projects are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetProjects")]
        public IActionResult GetProjects([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _projectRepo.GetProjects(request);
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

                _logger.LogError($"ProjectController GetProjects - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Get Projects Project
        /// <summary>
        /// Retrieves all approved projects based on the provided search criteria.
        /// </summary>
        /// <param name="request">An object containing the search criteria for retrieving active projects.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the list of active projects that match the search criteria.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no active projects are found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetActiveProjects")]
        public IActionResult GetActiveProjects([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _projectRepo.GetActiveProjects(request);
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

                _logger.LogError($"ProjectController GetProjects - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add
        /// <summary>
        /// Adds a new project or returns the necessary data like Customer,State,Supervisor,EmployeeTitle,JobClassType,BranchLocation and CustomTaxRates.
        /// </summary>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the data required for adding a new project or the result of the add operation.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no data is found.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the operation.
        /// </returns>
        [HttpGet]
        [Route("Add")]
        public IActionResult Add()
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _projectRepo.Add();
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
                _logger.LogError($"ProjectController Add - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Save & Update
        /// <summary>
        /// Saves or updates a project based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the project details to be saved or updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("Save")]
        public IActionResult Save([FromBody] ProjectViewModel request)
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
                if (request.ProjectId != Guid.Empty)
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
                response = _projectRepo.SaveProject(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Edit
        /// <summary>
        /// Retrieves the details of a specific project for editing.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project to be edited.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the project details.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("Edit")]
        public IActionResult Edit(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetProject(projectId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController Edit - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeApprovedStatus
        /// <summary>
        /// Changes the approved or reject status of a project based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the approval status and related details for the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null, the Id is empty, or the status is rejected without a reason.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the status change process.
        /// </returns>
        [HttpPost]
        [Route("ChangeApprovedStatus")]
        public IActionResult ChangeApprovedStatus(ApproveRejectProjectViewModel request)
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
                response = _projectRepo.ChangeApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController ChangeApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region ChangeCustomerApprovedStatus
        /// <summary>
        /// Changes the customer approved or reject status of a project based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the approval status and related details for the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null, the Id is empty, or the status is rejected without a reason.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the status change process.
        /// </returns>
        [HttpPost]
        [Route("ChangeCustomerApprovedStatus")]
        public IActionResult ChangeCustomerApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.Id == Guid.Empty || request.ApprovedStatus == (int)ApprovedStatusEnum.Rejected && string.IsNullOrEmpty(request.RejectReason))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;
                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _projectRepo.ChangeCustomerApprovedStatus(request, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController ChangeCustomerApprovedStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditEmployee
        /// <summary>
        /// Adds or edits an employee's details for a specified project. The method calculates the total markup percentage based on project details, and it either retrieves or initializes the details of the project employee based on whether it is in edit or add mode. In edit mode, it compares the current project with a template project (if provided) to determine if certain values should be retained or reset.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the detail table for the employee.</param>
        /// <param name="templateProjectId">The unique identifier of the template project, if applicable.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the add or edit operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the add or edit process.
        /// </returns>
        [HttpGet]
        [Route("AddEditEmployee")]
        public IActionResult AddEditEmployee(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddEditEmployee(projectId, detailTableId, templateProjectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddEditEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AddEditContractEmployee - Api Not Used Currently 

        //[HttpGet]
        //[Route("AddEditContractEmployee")]
        //public IActionResult AddEditContractEmployee(Guid projectId, Guid detailTableId, Guid templateProjectId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        if (projectId == Guid.Empty)
        //        {
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            response.Message = CommonString.InvalidInputValues;

        //            return StatusCode(response.Code, response);
        //        }
        //        response = _projectRepo.AddEditContractEmployee(projectId, detailTableId, templateProjectId);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"ProjectController AddEditContractEmployee - {ex}");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;
        //    }
        //    return StatusCode(response.Code, response);
        //}

        #endregion

        #region AddEditFleet
        /// <summary>
        /// Adds or edits fleet details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode, otherwise in add mode. It fetches and calculates 
        /// various details related to fleet and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the detail table for the fleet.</param>
        /// <param name="templateProjectId">The unique identifier of the template project, if applicable.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the add or edit operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the add or edit process.
        /// </returns>
        [HttpGet]
        [Route("AddEditFleet")]
        public IActionResult AddEditFleet(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddEditFleet(projectId, detailTableId, templateProjectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddEditFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AddEditEquipment
        /// <summary>
        /// Adds or edits equipment details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode, otherwise in add mode. It fetches and calculates 
        /// various details related to equipment and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the detail table for the equipment.</param>
        /// <param name="templateProjectId">The unique identifier of the template project, if applicable.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the add or edit operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the add or edit process.
        /// </returns>
        [HttpGet]
        [Route("AddEditEquipment")]
        public IActionResult AddEditEquipment(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddEditEquipment(projectId, detailTableId, templateProjectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddEditEquipment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AddEditHaul
        /// <summary>
        /// Adds or edits haul details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode; otherwise, it operates in add mode. It fetches and calculates 
        /// various details related to haul and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the detail table for the haul.</param>
        /// <param name="templateProjectId">The unique identifier of the template project, if applicable.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the add or edit operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the add or edit process.
        /// </returns>
        [HttpGet]
        [Route("AddEditHaul")]
        public IActionResult AddEditHaul(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddEditHaul(projectId, detailTableId, templateProjectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddEditHaul - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AddEditService
        /// <summary>
        /// Adds or edits service details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode; otherwise, it operates in add mode. It fetches and calculates 
        /// various details related to service and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the detail table for the service.</param>
        /// <param name="templateProjectId">The unique identifier of the template project, if applicable.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the add or edit operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the add or edit process.
        /// </returns>
        [HttpGet]
        [Route("AddEditService")]
        public IActionResult AddEditService(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddEditService(projectId, detailTableId, templateProjectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddEditService - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AddEditMaterial
        /// <summary>
        /// Adds or edits material details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode; otherwise, it operates in add mode. It fetches and calculates 
        /// various details related to material and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the detail table for the material.</param>
        /// <param name="templateProjectId">The unique identifier of the template project, if applicable.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the add or edit operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the add or edit process.
        /// </returns>
        [HttpGet]
        [Route("AddEditMaterial")]
        public IActionResult AddEditMaterial(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddEditMaterial(projectId, detailTableId, templateProjectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddEditMaterial - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region AddEditFleet
        /// <summary>
        /// Adds or edits asset details for a given project. If the detailTableId is not empty,
        /// the method operates in edit mode; otherwise, it operates in add mode. It fetches and calculates
        /// various details related to asset and customer information, including markup percentages,
        /// asset descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the detail table for the asset.</param>
        /// <param name="tabType">The type of tab (e.g., asset category) for the asset details.</param>
        /// <param name="templateProjectId">The unique identifier of the template project, if applicable.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the add or edit operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the projectId is empty or tabType is null or empty.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the add or edit process.
        /// </returns>
        [HttpGet]
        [Route("AddEditAsset")]
        public IActionResult AddEditAsset(Guid projectId, Guid detailTableId, string tabType, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || string.IsNullOrEmpty(tabType))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddEditAsset(projectId, detailTableId, tabType, templateProjectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddEditFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region SaveProjectJobItems
        /// <summary>
        /// Saves job items associated with a project.
        /// </summary>
        /// <param name="request">The <see cref="ProjectJobItemsViewModel"/> containing the details of the job items to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("SaveProjectJobItems")]
        public IActionResult SaveProjectJobItems([FromBody] ProjectJobItemsViewModel request)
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
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                request.UpdatedBy = Guid.Parse(userId);
                request.UpdatedDate = DateTime.UtcNow;
                response = _projectRepo.SaveProjectJobItems(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController SaveProjectJobItems - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region UpdateProjectStatus
        /// <summary>
        /// Updates the status of a project based on the provided details.
        /// </summary>
        /// <param name="request">The <see cref="ProjectDetailViewModel"/> containing the project ID and status details to be updated.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the update operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the project ID is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the update process.
        /// </returns>
        [HttpPost]
        [Route("UpdateProjectStatus")]
        public IActionResult UpdateProjectStatus([FromBody] ProjectDetailViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request.ProjectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string changesMadeby = firstName + ' ' + lastName;
                response = _projectRepo.UpdateProjectStatus(request, Guid.Parse(userId), changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController UpdateProjectSatus - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetEmployeeRateForProject
        /// <summary>
        /// Retrieves the rate for an employee on a specific project, considering various parameters.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="employeeId">The unique identifier of the employee.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <param name="UOMForCustomerAndVendorId">The unit of measure for customer and vendor.</param>
        /// <param name="extraMarkup">The extra markup percentage to apply.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the employee rate details for the project.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the project ID or employee ID is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the rate.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeeRateForProject")]
        public IActionResult GetEmployeeRateForProject(Guid projectId, Guid employeeId, Guid itemCodeId, Guid UOMForCustomerAndVendorId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || employeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetEmployeeRateForProject(projectId, employeeId, itemCodeId, UOMForCustomerAndVendorId, extraMarkup);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController GetEmployeeRateForProject - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region FillItemDescription

        //[HttpGet]
        //[Route("FillItemDescription")]
        //public IActionResult FillItemDescription(long vendorId, string jobTicketCateogy)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        if (vendorId <= 0 || string.IsNullOrEmpty(jobTicketCateogy))
        //        {
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            response.Message = CommonString.InvalidInputValues;

        //            return StatusCode(response.Code, response);
        //        }
        //        response = _projectRepo.FillItemDescription(vendorId, jobTicketCateogy);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"ProjectController FillItemDescription - {ex}");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;
        //    }
        //    return StatusCode(response.Code, response);
        //}
        //[HttpGet]
        //[Route("FillItemDescription")]
        //public IActionResult FillItemDescription(long vendorId, string jobTicketCateogy)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        if (vendorId <= 0 || string.IsNullOrEmpty(jobTicketCateogy))
        //        {
        //            response.Code = (int)HttpStatusCode.BadRequest;
        //            response.Message = CommonString.InvalidInputValues;

        //            return StatusCode(response.Code, response);
        //        }
        //        response = _projectRepo.FillVendorUOM(vendorId, jobTicketCateogy);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"ProjectController FillItemDescription - {ex}");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = CommonString.InternalServerError;
        //    }
        //    return StatusCode(response.Code, response);
        //}
        /// <summary>
        /// Retrieves the units of measure (UOM) for a specified vendor based on job ticket category.
        /// </summary>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <param name="jobTicketCateogy">The category of the job ticket.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the units of measure for the vendor.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the vendor ID is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the UOM.
        /// </returns>
        [HttpGet]
        [Route("FillVendorUOM")]
        public IActionResult FillVendorUOM(long vendorId, string jobTicketCateogy)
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
                response = _projectRepo.FillVendorUOM(vendorId, jobTicketCateogy);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController FillItemDescription - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetItemRateForProject
        /// <summary>
        /// Retrieves the rate for a specific item assigned to a project based on the vendor and rate type.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <param name="rateTypeId">The unique identifier of the rate type.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the rate information for the item assigned to the project.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided IDs are invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the rate.
        /// </returns>
        [HttpGet]
        [Route("GetItemRateForProject")]
        public IActionResult GetItemRateForProject(Guid projectId, long vendorId, Guid assignAssetId, Guid rateTypeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || vendorId <= 0 || assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetItemRateForProject(projectId, vendorId, assignAssetId, rateTypeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetItemClassRateForProject - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion


        #region GetUnitPriceForItem
        /// <summary>
        /// Retrieves the unit price for a specific item assigned to a project based on vendor and unit of measure (UOM) information.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="vendorId">The unique identifier of the vendor.</param>
        /// <param name="itemId">The unique identifier of the item.</param>
        /// <param name="vendorUOMId">The unique identifier of the vendor's unit of measure (UOM).</param>
        /// <param name="customerUOMId">The unique identifier of the customer's unit of measure (UOM).</param>
        /// <param name="extraMarkup">The extra markup percentage to be applied to the unit price.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the unit price information for the item assigned to the project.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided IDs are invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the unit price.
        /// </returns>
        [HttpGet]
        [Route("GetUnitPriceForItem")]
        public IActionResult GetUnitPriceForItem(Guid projectId, long vendorId, Guid itemId, Guid vendorUOMId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || vendorId <= 0 || itemId == Guid.Empty /*|| vendorUOMId == Guid.Empty*/)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetUnitPriceForItem(projectId, vendorId, itemId, vendorUOMId, customerUOMId, extraMarkup);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetItemCodeRateForProject - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region AddProjectJobItems
        /// <summary>
        /// Retrieves and adds job items associated with a specific project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of job items associated with the project.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided project ID is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while processing the request.
        /// </returns>
        [HttpGet]
        [Route("AddProjectJobItems")]
        public IActionResult AddProjectJobItems(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddProjectJobItems(projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddProjectJobItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }


        #endregion

        #region ProjectBidItemList
        /// <summary>
        /// Retrieves a list of bid items associated with a specific project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of bid items for the specified project.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided project ID is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the bid items.
        /// </returns>
        [HttpGet]
        [Route("ProjectBidItemList")]
        public IActionResult ProjectBidItemList(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.ProjectBidItemList(projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController ProjectBidItemList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region EditProjectJobItems
        /// <summary>
        /// Retrieves editable job items for a specific project based on the provided bid class and bid item IDs.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="bidClassId">The unique identifier of the bid class.</param>
        /// <param name="bidItemId">The unique identifier of the bid item.</param>
        /// <param name="templateProjectId">The unique identifier of the template project (optional).</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the editable job items for the specified project, bid class, and bid item.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided IDs are invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the job items.
        /// </returns>
        [HttpGet]
        [Route("EditProjectJobItems")]
        public IActionResult EditProjectJobItems(Guid projectId, Guid bidClassId, Guid bidItemId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || bidClassId == Guid.Empty || bidItemId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.EditProjectJobItems(projectId, bidClassId, bidItemId, templateProjectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController EditProjectJobItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Load Project Template
        /// <summary>
        /// Loads a project template and applies it to the specified project.
        /// </summary>
        /// <param name="templateId">The unique identifier of the project template.</param>
        /// <param name="projectId">The unique identifier of the project to which the template will be applied.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the template loading operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if any of the provided IDs are invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while loading the template.
        /// </returns>
        [HttpGet]
        [Route("LoadProjectTemplate")]
        public IActionResult LoadProjectTemplate(Guid templateId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (templateId == Guid.Empty || projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.LoadProjectTemplate(templateId, projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController LoadProjectTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Load Project Task Template
        /// <summary>
        /// Loads a project task template and applies it to the specified project.
        /// </summary>
        /// <param name="templateId">The unique identifier of the project task template.</param>
        /// <param name="projectId">The unique identifier of the project to which the task template will be applied.</param>
        /// <returns>
        /// An <see cref=" ApiResponseModel"/> containing the result of the task template loading operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if either of the provided IDs are invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while loading the template.
        /// </returns>
        [HttpGet]
        [Route("LoadProjectTaskTemplate")]
        public IActionResult LoadProjectTaskTemplate(Guid templateId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (templateId == Guid.Empty || projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.LoadProjectTaskTemplate(templateId, projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController LoadProjectTaskTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Get Quote Detail - old method
        /// <summary>
        /// Retrieves the quote details for the specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which to retrieve the quote details.</param>
        /// <param name="isSubTotalOnly">A boolean flag indicating whether to retrieve only the subtotal details (true) or the full quote details (false).</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the quote detail retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the project ID is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the quote details.
        /// </returns>
        [HttpGet]
        [Route("GetQuoteDetail")]
        public IActionResult GetQuoteDetail(Guid projectId, bool isSubTotalOnly)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string currentUserName = firstName + ' ' + lastName;
                response = _projectRepo.GetQuoteDetail(projectId, isSubTotalOnly, currentUserName);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetQuoteDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion


        #region Get Quote Detail
        /// <summary>
        /// Retrieves the quote details for the specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which to retrieve the quote details.</param>
        /// <param name="isSubTotalOnly">A boolean flag indicating whether to retrieve only the subtotal details (true) or the full quote details (false).</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the quote detail retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the project ID is invalid.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the quote details.
        /// </returns>
        [HttpGet]
        [Route("GetSendQuoteDetail")]
        public IActionResult GetSendQuoteDetail(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var firstName = _claimsHelper.GetFirstNameFromClaims(User.Identity as ClaimsIdentity);
                var lastName = _claimsHelper.GetLastNameFromClaims(User.Identity as ClaimsIdentity);
                string currentUserName = firstName + ' ' + lastName;
                response = _projectRepo.GetSendQuoteDetail(projectId,  currentUserName);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetSendQuoteDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region Send Quote Template
        /// <summary>
        /// Sends a project quotation to the customer via email. The quotation is attached as a PDF file.
        /// </summary>
        /// <param name="request">The request containing the project ID and the PDF file to be sent.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required parameters.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while sending the quote template.
        /// </returns>
        [HttpPost]
        [Route("SendQuoteTemplate")]
        public IActionResult SendQuoteTemplate(QuoteOptionsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ProjectId == Guid.Empty || request.PdfFileBytes == null || request.PdfFileBytes.Length < 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.SendQuoteTemplate(request);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController SendQuoteTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region Add Automatic Fleet
        /// <summary>
        /// Adds automatic fleet details to a project based on the provided employee and other parameters.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project where the fleet details will be added.</param>
        /// <param name="employeeId">The unique identifier of the employee associated with the fleet.</param>
        /// <param name="hours">The number of hours for the fleet operation.</param>
        /// <param name="refId">A reference identifier related to the fleet operation.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if any of the input parameters are invalid or missing.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while adding the fleet details.
        /// </returns>
        [HttpGet]
        [Route("AddAutomaticFleet")]
        public IActionResult AddAutomaticFleet(Guid projectId, Guid employeeId, int hours, Guid refId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || employeeId == Guid.Empty || refId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.AddAutomaticFleet(projectId, employeeId, hours, refId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController AddAutomaticFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region GetProjectsCustomerData
        /// <summary>
        /// Retrieves project data associated with a specific customer.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer whose project data is to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the data retrieval operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is invalid (less than or equal to zero).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while retrieving the data.
        /// </returns>
        [HttpGet]
        [Route("GetProjectsCustomerData")]
        public IActionResult GetProjectsCustomerData(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetProjectsCustomerData(customerId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetProjectsCustomerData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion

        #region DeleteJobBid
        /// <summary>
        /// Deletes a job bid based on the specified job bid ID.
        /// </summary>
        /// <param name="jobBidId">The unique identifier of the job bid to be deleted.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the deletion operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the job bid ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the deletion process.
        /// </returns>
        [HttpDelete]
        [Route("DeleteJobBid")]
        public IActionResult DeleteJobBid(Guid jobBidId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (jobBidId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                response = _projectRepo.DeleteJobBid(jobBidId, Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController Delete - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetRawUnitCostForAsset
        /// <summary>
        /// Retrieves the raw unit cost for a specific asset associated with a customer.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <param name="customerId">The unique identifier of the customer.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the raw unit cost of the asset.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the assigned asset ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetRawUnitCostForAsset")]
        public IActionResult GetRawUnitCostForAsset(Guid assignAssetId, long customerId)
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
                response = _projectRepo.GetRawUnitCostForAsset(assignAssetId, customerId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController GetRawUnitCostForAsset - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        #region GetUnitPriceForAsset
        /// <summary>
        /// Retrieves the unit price for a specific asset within a project, based on the customer unit of measure and an additional markup.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="assignAssetId">The unique identifier of the assigned asset.</param>
        /// <param name="customerUOMId">The unique identifier of the customer's unit of measure.</param>
        /// <param name="extraMarkup">An additional markup to be applied to the unit price.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the unit price of the asset.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the project ID or assigned asset ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetUnitPriceForAsset")]
        public IActionResult GetUnitPriceForAsset(Guid projectId, Guid assignAssetId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty || assignAssetId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetUnitPriceForAsset(projectId, assignAssetId, customerUOMId, extraMarkup);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetUnitPriceForAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion
        /// <summary>
        /// Retrieves customer data based on the provided customer ID, job class type ID, lease location ID, and branch location ID.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer. Must be greater than 0.</param>
        /// <param name="jobClassTypeId">The unique identifier of the job class type.</param>
        /// <param name="leaseLocationId">The unique identifier of the lease location.</param>
        /// <param name="branchLocationId">The unique identifier of the branch location.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the customer data.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is invalid (i.e., less than or equal to 0).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerData")]
        public IActionResult GetCustomerData(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetCustomerData(customerId, jobClassTypeId, leaseLocationId, branchLocationId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController GetCustomerData - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region GetEmployeeTitleUnitAndPrice
        /// <summary>
        /// Retrieves the title, unit, and price associated with a specific employee's per diem ID.
        /// </summary>
        /// <param name="perDiemId">The unique identifier of the per diem.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the employee's title, unit, and price information.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the per diem ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeeTitleUnitAndPrice")]
        public IActionResult GetEmployeeTitleUnitAndPrice(Guid perDiemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (perDiemId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetEmployeeTitleUnitAndPrice(perDiemId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetEmployeeTitleUnitAndPrice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #endregion

        /// <summary>
        /// Retrieves the title of a specific employee based on the provided employee ID.
        /// </summary>
        /// <param name="employeeId">The unique identifier of the employee.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the employee's title.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the employee ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetEmployeeTitle")]
        public IActionResult GetEmployeeTitle(Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (employeeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetEmployeeTitle(employeeId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController GetEmployeeTitle - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the unit of measure (UOM) for a specific customer based on the provided customer ID and item code ID.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer. Must be greater than 0.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the customer's unit of measure.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is less than or equal to 0, or if the item code ID is an empty GUID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerUOM")]
        public IActionResult GetCustomerUOM(long customerId, Guid itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetCustomerUOM(customerId, itemCodeId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetCustomerUOM - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the unit of measure (UOM) for a specific customer, employee, and project based on the provided customer ID, item code ID, and project ID.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer. Must be greater than 0.</param>
        /// <param name="itemCodeId">The unique identifier of the item code.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the customer's unit of measure for the specified employee and project.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the customer ID is less than or equal to 0, or if the item code ID is an empty GUID.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetCustomerUOMForEmployee")]
        public IActionResult GetCustomerUOMForEmployee(long customerId, Guid itemCodeId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (customerId <= 0 || itemCodeId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.GetCustomerUOMForEmployee(customerId, itemCodeId, projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController GetCustomerUOM - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }

        #region ViewHistoryDetail
        /// <summary>
        /// Retrieves the details of a specific history entry based on the provided history ID.
        /// </summary>
        /// <param name="historyId">The unique identifier of the history entry.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the details of the history entry.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the history ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("ViewHistoryDetail")]
        public IActionResult ViewHistoryDetail(Guid historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (historyId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.ViewHistoryDetail(historyId);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController ViewHistoryDetail - {ex}");
            }
            return StatusCode(response.Code, response);
        }
        #endregion
        /// <summary>
        /// Retrieves the all billing details for a specific project based on the provided search request model.
        /// </summary>
        /// <param name="request">The <see cref="SearchRequestModel"/> containing the search criteria for retrieving project billing details.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the billing details of the project.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no records are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetProjectBilling")]
        public IActionResult GetProjectBilling([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _projectRepo.GetProjectBilling(request);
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

                _logger.LogError($"ProjectController GetProjectBilling - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the tickets associated with a specific project based on the provided project ID.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of tickets for the project.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the project ID is invalid (i.e., an empty GUID).
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no tickets are found for the project.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetTickets")]
        public IActionResult GetTickets(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "purchase Order Id";

                    return StatusCode(response.Code, response);
                }

                var result = _projectRepo.GetTickets(projectId);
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

                _logger.LogError($"ProjectController GetTickets - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        #region Save Customer
        /// <summary>
        /// Saves the customer information provided in the request. 
        /// Creates a new customer record if the customer ID is not provided or updates an existing one if the customer ID is specified.
        /// </summary>
        /// <param name="request">The <see cref="CustomerViewModel"/> containing the customer details to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or contains invalid data (e.g., missing customer name or invalid phone number).
        /// Returns <see cref="HttpStatusCode.AlreadyReported"/> if a customer with the same name already exists.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("SaveCust")]
        public IActionResult SaveCust([FromBody] CustomerViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.CustomerName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }

                if (!string.IsNullOrEmpty(request.Phone) && !request.Phone.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _projectRepo.IsDuplicateCustomer(request.CustomerName, request.CustomerId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Customer {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.CustomerId > 0)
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
                response = _projectRepo.SaveCustomer(request, changesMadeby);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"Project Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #endregion
        /// <summary>
        /// Saves the customer representative (foreman) information provided in the request. 
        /// Creates a new customer representative record if the representative ID is not provided or updates an existing one if the representative ID is specified.
        /// </summary>
        /// <param name="request">The <see cref="CustomerForemanViewModel"/> containing the representative details to be saved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or contains invalid data (e.g., missing first name or invalid phone number).
        /// Returns <see cref="HttpStatusCode.AlreadyReported"/> if a customer representative with the same name already exists.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the save process.
        /// </returns>
        [HttpPost]
        [Route("SaveCustomerRepresentative")]
        public IActionResult SaveCustomerRepresentative([FromBody] CustomerForemanViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || string.IsNullOrEmpty(request.FirstName))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                if (!string.IsNullOrEmpty(request.Phone) && !request.Phone.All(Char.IsDigit))
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PhoneNumberOnlyAllowNumberMsg;
                    return StatusCode(response.Code, response);
                }
                var isDuplicate = _projectRepo.IsDuplicateCustomerForeman(request.FirstName, request.LastName, request.CustomerForemanId);
                if (isDuplicate)
                {
                    response.Code = (int)HttpStatusCode.AlreadyReported;
                    response.Message = $"Customer Foreman {CommonString.AlreadyExist}";

                    return StatusCode(response.Code, response);
                }
                var userId = _claimsHelper.GetUserIdFromClaims(User.Identity as ClaimsIdentity);
                if (request.CustomerForemanId != Guid.Empty)
                {
                    request.UpdatedBy = Guid.Parse(userId);
                    request.UpdatedDate = DateTime.UtcNow;
                }
                else
                {
                    request.CreatedBy = Guid.Parse(userId);
                    request.CreatedDate = DateTime.UtcNow;
                }
                response = _projectRepo.SaveCustomerForeman(request);
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"CustomerForemanController Save - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves all bid tickets that have been billed out based on the provided search request model.
        /// </summary>
        /// <param name="request">The <see cref="SearchRequestModel"/> containing the search criteria for retrieving bid tickets that have been billed out.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of billed-out bid tickets.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no bid tickets are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetBidTicketsBilledOut")]
        public IActionResult GetBidTicketsBilledOut([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _projectRepo.GetBidTicketsBilledOut(request);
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

                _logger.LogError($"ProjectController GetBidTicketsBilledOut - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves the total billed-out amount for bid tickets associated with the specified project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which the billed-out amount is to be retrieved.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the total billed-out amount for the bid tickets associated with the project.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the provided <paramref name="projectId"/> is empty.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no bid tickets are found for the specified project.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpGet]
        [Route("GetBidTicketsBilledOutAmount")]
        public IActionResult GetBidTicketsBilledOutAmount(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (projectId == Guid.Empty)
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.PleaseProvide + "purchase Order Id";

                    return StatusCode(response.Code, response);
                }

                var result = _projectRepo.GetBidTicketsBilledOutAmount(projectId);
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

                _logger.LogError($"ProjectController GetBidTicketsBilledOutAmount - {ex}");
            }
            return StatusCode(response.Code, response);
        }

        /// <summary>
        /// Retrieves all invoiced tickets based on the search criteria provided in the request.
        /// </summary>
        /// <param name="request">An instance of <see cref="SearchRequestModel"/> containing the search criteria for retrieving invoiced tickets.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the list of invoiced tickets that match the search criteria.
        /// Returns <see cref="HttpStatusCode.NotFound"/> if no invoiced tickets are found based on the search criteria.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the retrieval process.
        /// </returns>
        [HttpPost]
        [Route("GetInvoicedTickets")]
        public IActionResult GetInvoicedTickets([FromBody] SearchRequestModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var result = _projectRepo.GetInvoicedTickets(request);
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

                _logger.LogError($"ProjectController GetInvoicedTickets - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region Save & Update
        /// <summary>
        /// create Quote Pdf based on the provided request data.
        /// </summary>
        /// <param name="request">An object containing the project details to be create Quote Pdf.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> indicating the result of the save operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is null.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs during the create Quote Pdf process.
        /// </returns>
        [HttpPost]
        [Route("CreateQuotePdf")]
        public async Task<IActionResult> CreateQuotePdf([FromBody] GetSendQuoteDetailViewModel request)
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
                response =await _projectRepo.CreateQuotePdf(request,Guid.Parse(userId));
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;

                _logger.LogError($"ProjectController CreateQuotePdf - {ex}");
            }
            return StatusCode(response.Code, response);
        }


        #region Send Quote - currenly use this 
        /// <summary>
        /// Sends a project quotation to the customer via email. 
        /// </summary>
        /// <param name="request">The request containing the project ID and the PDF file to be sent.</param>
        /// <returns>
        /// An <see cref="ApiResponseModel"/> containing the result of the operation.
        /// Returns <see cref="HttpStatusCode.BadRequest"/> if the request is invalid or missing required parameters.
        /// Returns <see cref="HttpStatusCode.InternalServerError"/> if an exception occurs while sending the quote template.
        /// </returns>
        [HttpPost]
        [Route("SendQuote")]
        public IActionResult SendQuote(GetSendQuoteViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                if (request == null || request.ProjectId == Guid.Empty )
                {
                    response.Code = (int)HttpStatusCode.BadRequest;
                    response.Message = CommonString.InvalidInputValues;

                    return StatusCode(response.Code, response);
                }
                response = _projectRepo.SendQuoteEmail(request);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController SendQuoteEmail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return StatusCode(response.Code, response);
        }
        #endregion


      

        #endregion
    }
}
