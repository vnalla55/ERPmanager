using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using Rogue.Web.Common;
using Rogue.Web.Helpers;
using Rogue.Web.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;

namespace Rogue.Web.Controllers
{
    [ValidateLogin]
    public class ProjectInvoiceController : Controller
    {
        private readonly ILogger<ProjectInvoiceController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private IWebHostEnvironment _hostEnvironment;

        public ProjectInvoiceController(ILogger<ProjectInvoiceController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IWebHostEnvironment environment)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _hostEnvironment = environment;
        }

        /// <summary>
        /// Returns the main view for the Project Invoices page.
        /// </summary>
        /// <returns>
        /// A ViewResult representing the main view for the Project Invoices page.
        /// </returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Prepares the view model for adding a new project invoice and returns a partial view for invoice generation.
        /// </summary>
        /// <param name="remainigAmount">The remaining amount to be invoiced.</param>
        /// <param name="JobTicketIdArr">A list of job ticket IDs associated with the invoice.</param>
        /// <param name="ProjectId">The ID of the project for which the invoice is being generated.</param>
        /// <returns>
        /// A PartialViewResult representing the partial view for invoice generation, populated with the <see cref="AddProjectInvoiceViewModel"/>.
        /// <br/>If an exception occurs, it logs the error and returns an empty view model.
        /// </returns>
        public IActionResult AddInvoice(decimal remainigAmount, List<Guid> JobTicketIdArr, Guid ProjectId)
        {
            try
            {
                AddProjectInvoiceViewModel addProjectInvoiceViewModel = new AddProjectInvoiceViewModel();
                addProjectInvoiceViewModel.RemainingTotal = remainigAmount;
                addProjectInvoiceViewModel.JobTicketId = JobTicketIdArr;
                addProjectInvoiceViewModel.ProjectId = ProjectId;
                return PartialView("_GenertaeInvoice", addProjectInvoiceViewModel);

            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectInvoice - AddInvoice  {ex.Message}");
                return PartialView("_GenertaeInvoice", new AddProjectInvoiceViewModel());
            }
        }

        /// <summary>
        /// Creates a new project invoice by sending the provided invoice details to the server and returns the corresponding view.
        /// </summary>
        /// <param name="request">An instance of <see cref="AddProjectInvoiceViewModel"/> containing the details of the invoice to be created.</param>
        /// <returns>
        /// A ViewResult representing the view for displaying the created project invoice or updating the invoice details.
        /// <br/>If the response is successful, it populates the view model with the invoice data returned by the server.
        /// <br/>If the response is not successful, it returns a view with the provided request details.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error response.
        /// </returns>
        public async Task<IActionResult> CreateInvoice(AddProjectInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ProjectInvoice/AddProjectInvoice", requestBody, tokenValue);
                ProjectInvoiceViewModel projectInvoiceViewModel = new ProjectInvoiceViewModel();

                ViewBag.ProjectID = request.ProjectId;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    projectInvoiceViewModel = JsonConvert.DeserializeObject<ProjectInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    projectInvoiceViewModel.ProjectId = request.ProjectId;
                    projectInvoiceViewModel.RemainingTotal = request.RemainingTotal;
                    //projectInvoiceViewModel.RemainingTotal = request.ProjectAmounts;
                    projectInvoiceViewModel.ProjectAmounts = request.ProjectAmounts;
                    projectInvoiceViewModel.ProjectInvoiceAmount = request.ProjectAmounts;
                    projectInvoiceViewModel.JobTicketIds = request.JobTicketId;
                    projectInvoiceViewModel.hdnJobTicketIds = request.JobTicketId;
                    return View(projectInvoiceViewModel);
                }
                else
                {
                    projectInvoiceViewModel.ProjectId = request.ProjectId;
                    projectInvoiceViewModel.RemainingTotal = request.RemainingTotal;
                    projectInvoiceViewModel.ProjectAmounts = request.ProjectAmounts;
                    projectInvoiceViewModel.ProjectInvoiceAmount = request.ProjectAmounts;
                    projectInvoiceViewModel.JobTicketIds = request.JobTicketId;
                    projectInvoiceViewModel.hdnJobTicketIds = request.JobTicketId;
                    return View(projectInvoiceViewModel);
                }

            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectInvoice - CreateInvoice  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Calculates the due date of an invoice based on the provided invoice date and payment term.
        /// </summary>
        /// <param name="invoiceDate">The date when the invoice was issued.</param>
        /// <param name="Term">The number of days after the invoice date by which the invoice is due.</param>
        /// <returns>
        /// A JsonResult containing the calculated due date of the invoice.
        /// <br/>The due date is computed by adding the payment term to the invoice date.
        /// </returns>
        public IActionResult GetInvoiceDueDate(DateTime invoiceDate, double Term)
        {
            var DueDate = invoiceDate.AddDays(Term);
            return Json(new { data = DueDate });
        }


        /// <summary>
        /// Saves the details of a project invoice by sending the provided invoice data to the server.
        /// </summary>
        /// <param name="request">An instance of <see cref="ProjectInvoiceViewModel"/> containing the details of the invoice to be saved.</param>
        /// <returns>
        /// A JsonResult indicating the outcome of the save operation.
        /// <br/>If the save operation is successful, it returns a JsonResult with the response data from the server.
        /// <br/>If the save operation is not successful, it returns a JsonResult with the response data from the server.
        /// <br/>If an exception occurs, it logs the error and returns a JsonResult with an internal server error response.
        /// </returns>
        public async Task<IActionResult> ProjectInvoiceSave(ProjectInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("ProjectInvoice/SaveProjectInvoice", requestBody, tokenValue);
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
                _logger.LogError($"ProjectInvoice - ProjectInvoiceSave  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Adds a new invoice detail by sending the provided project and job ticket information to the server and returns a partial view for invoice detail input.
        /// </summary>
        /// <param name="projectId">The ID of the project for which the invoice detail is being added.</param>
        /// <param name="jobTicketIds">A list of job ticket IDs associated with the invoice detail.</param>
        /// <param name="projectInvoiceAmount">The amount of the project invoice.</param>
        /// <param name="index">An optional index used to set the view bag for the detail input.</param>
        /// <returns>
        /// A PartialViewResult representing the partial view for adding invoice details, populated with a <see cref="ProjectInvoiceDetailViewModel"/>.
        /// <br/>If the server response is successful and contains data, the view model is populated with the details returned by the server.
        /// <br/>If the response is not successful or an exception occurs, the view model is populated with default values.
        /// </returns>
        public async Task<IActionResult> AddInvoiceDetail(Guid projectId, List<Guid> jobTicketIds, decimal projectInvoiceAmount = 0, decimal index = 0)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ViewBag.Index = Convert.ToInt32(index + 1);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                AddInvoiceDetailRequestModel addInvoiceDetailRequestModel = new AddInvoiceDetailRequestModel()
                {
                    JobTicketIds = jobTicketIds,
                    ProjectId = projectId,
                    ProjectInvoiceAmount = projectInvoiceAmount
                };
                string requestBody = JsonConvert.SerializeObject(addInvoiceDetailRequestModel, Formatting.Indented);
                response = await _apiHelper.PostAsync("ProjectInvoice/AddInvoiceDetail", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectInvoiceDetailViewModel projectInvoiceDetailViewModel = JsonConvert.DeserializeObject<ProjectInvoiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    projectInvoiceDetailViewModel.ListOfAmountOrPercentage = CommonMethods.GetEnumLst<AmountOrPercentageEnum>();
                    return PartialView("_AddInvoiceDetail", projectInvoiceDetailViewModel);
                }
                else
                {
                    ProjectInvoiceDetailViewModel projectInvoiceDetailBlankModel = new ProjectInvoiceDetailViewModel();
                    projectInvoiceDetailBlankModel.ListOfAmountOrPercentage = CommonMethods.GetEnumLst<AmountOrPercentageEnum>();
                    return PartialView("_AddInvoiceDetail", projectInvoiceDetailBlankModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectInvoice - AddInvoiceDetail  {ex}");
                ProjectInvoiceDetailViewModel projectInvoiceDetailBlankModel = new ProjectInvoiceDetailViewModel();
                projectInvoiceDetailBlankModel.ListOfAmountOrPercentage = CommonMethods.GetEnumLst<AmountOrPercentageEnum>();
                return PartialView("_AddInvoiceDetail", projectInvoiceDetailBlankModel);
            }
        }

        /// <summary>
        /// Retrieves the price and tax information based on the provided project ID, bid class or item ID, and job ticket count.
        /// </summary>
        /// <param name="projectId">The ID of the project for which the price and tax information is requested.</param>
        /// <param name="bidClassOrItemId">The ID of the bid class or item for which the price and tax information is being retrieved.</param>
        /// <param name="noOfJobticketCount">The number of job tickets associated with the price and tax calculation.</param>
        /// <returns>
        /// A JsonResult containing the price and tax information for the specified parameters.
        /// <br/>If the server response is successful and contains data, it returns the response data in JSON format.
        /// <br/>If the response is not successful or an exception occurs, it returns the response data in JSON format with an internal server error code.
        /// </returns>
        /// <remarks>
        /// For BidItem & bid Class
        /// </remarks>
        public async Task<IActionResult> GetPriceAndTax(Guid projectId, Guid bidClassOrItemId, int noOfJobticketCount)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ProjectInvoice/GetPriceAndTax?projectId=" + projectId + "&bidClassOrItemId=" + bidClassOrItemId + "&noOfJobticketCount=" + noOfJobticketCount, tokenValue);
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

                _logger.LogError($"ProjectInvoice - GetPriceAndTax  {ex}");
                return Json(response);
            }
        }

        /// <summary>
        /// Retrieves the details of a project invoice for editing based on the provided invoice ID.
        /// </summary>
        /// <param name="id">The ID of the project invoice to be retrieved.</param>
        /// <returns>
        /// If the retrieval is successful and the invoice data is found:
        /// - Returns a view based on whether the invoice is standalone or not. 
        ///   - For standalone invoices, it returns the "AddStandaloneInvoice" view.
        ///   - For non-standalone invoices, it returns the "EditGenerateInvoice" view.
        /// 
        /// If the retrieval is unsuccessful or an error occurs:
        /// - Returns null if the data is not found.
        /// - Returns a JSON response with an error message and status code in case of an exception.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "ProjectInvoice/GetByIdCombineAndGenerateInvoice" API endpoint to fetch the details of the invoice.
        /// The request is authenticated using a token retrieved from the user's claims.
        /// The response is deserialized into a <see cref="ProjectInvoiceViewModel"/> object.
        /// Depending on the `IsStandalone` property of the view model, it selects the appropriate view for the invoice.
        /// If an exception occurs, an internal server error response is logged and returned.
        /// </remarks>
        public async Task<IActionResult> EditProjectInvoice(Guid invoiceId,Guid ProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ProjectInvoice/GetByIdCombineAndGenerateInvoice?id=" + invoiceId, tokenValue);
                ViewBag.ProjectId = ProjectId;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ProjectInvoiceViewModel projectInvoiceViewModel = JsonConvert.DeserializeObject<ProjectInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("EditInvoice", projectInvoiceViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectInvocie - EditProjectInvoice  {ex.Message}");
                return Json(response);
            }
        }
    }
}
