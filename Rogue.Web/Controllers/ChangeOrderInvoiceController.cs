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
    public class ChangeOrderInvoiceController : Controller
    {
        private readonly ILogger<ChangeOrderInvoiceController> _logger;
        private readonly IClaimsHelper _claimsHelper;
        private readonly IApiHelper _apiHelper;
        private IWebHostEnvironment _hostEnvironment;

        public ChangeOrderInvoiceController(ILogger<ChangeOrderInvoiceController> logger, IClaimsHelper claimsHelper, IApiHelper apiHelper, IWebHostEnvironment environment)
        {
            _logger = logger;
            _claimsHelper = claimsHelper;
            _apiHelper = apiHelper;
            _hostEnvironment = environment;
        }

        /// <summary>
        /// Renders the default view for the controller.
        /// </summary>
        /// <returns>
        /// An <see cref="IActionResult"/> that represents the result of the operation:
        /// <list type="bullet">
        ///     <item>
        ///         Returns the view associated with the current action method, typically the default view for the controller.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method is responsible for returning the default view of the controller. It does not perform any additional logic or data retrieval.
        /// </remarks>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Generates an invoice for the specified change order and job tickets.
        /// </summary>
        /// <param name="remainigAmount">The remaining amount to be invoiced.</param>
        /// <param name="JobTicketIdArr">A list of job ticket IDs associated with the invoice.</param>
        /// <param name="ChangeOrderId">The ID of the change order related to the invoice.</param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> that renders the partial view for generating the invoice.
        /// <list type="bullet">
        ///     <item>
        ///         Returns a partial view named "_GenertaeInvoice" with an instance of <see cref="AddChangeOrderInvoiceViewModel"/> containing the invoice details.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method prepares the data needed to generate an invoice based on the provided remaining amount, job ticket IDs, and change order ID.
        /// It returns a partial view for rendering the invoice. If an exception occurs, it logs the error and returns an empty view model.
        /// </remarks>
        public IActionResult AddInvoice(decimal remainigAmount, List<Guid> JobTicketIdArr, Guid ChangeOrderId)
        {
            try
            {
                AddChangeOrderInvoiceViewModel addProjectInvoiceViewModel = new AddChangeOrderInvoiceViewModel();
                addProjectInvoiceViewModel.RemainingTotal = remainigAmount;
                addProjectInvoiceViewModel.JobTicketId = JobTicketIdArr;
                addProjectInvoiceViewModel.ChangeOrderId = ChangeOrderId;
                return PartialView("_GenertaeInvoice", addProjectInvoiceViewModel);

            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderInvoice - AddInvoice  {ex.Message}");
                return PartialView("_GenertaeInvoice", new AddProjectInvoiceViewModel());
            }
        }

        /// <summary>
        /// Creates a new change order invoice and returns a view with the invoice details.
        /// </summary>
        /// <param name="request">An instance of <see cref="AddChangeOrderInvoiceViewModel"/> containing the details for the invoice.</param>
        /// <returns>
        /// A <see cref="IActionResult"/> that returns a view with the <see cref="ChangeOrderInvoiceViewModel"/> populated with the invoice details.
        /// <list type="bullet">
        ///     <item>
        ///         Returns a view containing an instance of <see cref="ChangeOrderInvoiceViewModel"/>. The view is populated with the details from the request if the invoice creation is successful.
        ///     </item>
        ///     <item>
        ///         Returns the same view model with details populated from the request if the invoice creation is not successful.
        ///     </item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This method serializes the request object and sends it to the API to create a new change order invoice. It processes the response to populate a view model for the invoice.
        /// If the API call is successful, the view model is populated with the response data. If not, it falls back to the data from the request. In case of an exception, the method logs the error and returns a JSON response with the error details.
        /// </remarks>
        public async Task<IActionResult> CreateInvoice(AddChangeOrderInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Formatting.Indented);
                response = await _apiHelper.PostAsync("ChangeOrderInvoice/AddChangeOrderInvoice", requestBody, tokenValue);
                ViewBag.ChangeOrderId = request.ChangeOrderId;
                ChangeOrderInvoiceViewModel projectInvoiceViewModel = new ChangeOrderInvoiceViewModel();
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    projectInvoiceViewModel = JsonConvert.DeserializeObject<ChangeOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    projectInvoiceViewModel.ChangeOrderId = request.ChangeOrderId;
                    projectInvoiceViewModel.RemainingTotal = request.RemainingTotal;
                    projectInvoiceViewModel.ChangeOrderAmount = request.ChangeOrderAmounts;
                    projectInvoiceViewModel.ChangeOrderInvoiceAmount = request.ChangeOrderAmounts;
                    projectInvoiceViewModel.JobTicketIds = request.JobTicketId;
                    projectInvoiceViewModel.hdnJobTicketIds = request.JobTicketId;
                    return View(projectInvoiceViewModel);
                }
                else
                {
                    projectInvoiceViewModel.ChangeOrderId = request.ChangeOrderId;
                    projectInvoiceViewModel.RemainingTotal = request.ChangeOrderAmounts;
                    projectInvoiceViewModel.ChangeOrderAmount = request.ChangeOrderAmounts;
                    projectInvoiceViewModel.ChangeOrderInvoiceAmount = request.ChangeOrderAmounts;
                    projectInvoiceViewModel.JobTicketIds = request.JobTicketId;
                    projectInvoiceViewModel.hdnJobTicketIds = request.JobTicketId;
                    return View(projectInvoiceViewModel);
                }

            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ChangeOrderInvoice - CreateInvoice  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Calculates the due date for an invoice based on the given invoice date and payment term.
        /// </summary>
        /// <param name="invoiceDate">The date of the invoice.</param>
        /// <param name="Term">The payment term in days, used to calculate the due date.</param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the calculated due date.
        /// The returned JSON object includes:
        /// <list type="bullet">
        ///     <item>
        ///         <term>data</term>
        ///         <description>The calculated due date as a <see cref="DateTime"/>.</description>
        ///     </item>
        /// </list>
        /// </returns>
        /// <example>
        /// Example usage:
        /// <code>
        /// var result = GetInvoiceDueDate(new DateTime(2024, 8, 16), 30);
        /// // result: { "data": "2024-09-15T00:00:00" }
        /// </code>
        /// </example>
        /// <remarks>
        /// This method adds the specified number of days (Term) to the invoice date to calculate the due date.
        /// </remarks>
        public IActionResult GetInvoiceDueDate(DateTime invoiceDate, double Term)
        {
            var DueDate = invoiceDate.AddDays(Term);
            return Json(new { data = DueDate });
        }

        /// <summary>
        /// Saves a change order invoice based on the provided invoice details.
        /// </summary>
        /// <param name="request">
        /// A <see cref="ChangeOrderInvoiceViewModel"/> object containing the details of the change order invoice to be saved.
        /// </param>
        /// <returns>
        /// A <see cref="JsonResult"/> representing the outcome of the save operation.
        /// The JSON object may contain the following:
        /// <list type="bullet">
        ///     <item>
        ///         <term>Code</term>
        ///         <description>The HTTP status code of the operation.</description>
        ///     </item>
        ///     <item>
        ///         <term>Data</term>
        ///         <description>Any additional data returned by the save operation, if applicable.</description>
        ///     </item>
        ///     <item>
        ///         <term>Message</term>
        ///         <description>An error message if the operation fails.</description>
        ///     </item>
        /// </list>
        /// </returns>
        /// <example>
        /// Example usage:
        /// <code>
        /// var result = ChangeOrderInvoiceSave(changeOrderInvoiceViewModel);
        /// // result: { "Code": 200, "Data": { ... }, "Message": null }
        /// </code>
        /// </example>
        /// <remarks>
        /// This method calls an external API endpoint (`ChangeOrderInvoice/SaveChangeOrderInvoice`) to save the invoice data.
        /// It handles any exceptions that may occur and logs error details using the application's logging mechanism.
        /// </remarks>
        public async Task<IActionResult> ChangeOrderInvoiceSave(ChangeOrderInvoiceViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);

                string requestBody = JsonConvert.SerializeObject(request, Newtonsoft.Json.Formatting.Indented);
                response = await _apiHelper.PostAsync("ChangeOrderInvoice/SaveChangeOrderInvoice", requestBody, tokenValue);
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
                _logger.LogError($"ChangeOrderInvoice - ChangeOrderInvoiceSave  {ex.Message}");
                return Json(response);
            }
        }

        /// <summary>
        /// Adds the details of an invoice for a specified change order.
        /// </summary>
        /// <param name="changeOrderId">
        /// The unique identifier for the change order.
        /// </param>
        /// <param name="jobTicketIds">
        /// A list of unique identifiers representing the job tickets associated with the change order.
        /// </param>
        /// <param name="changeOrderInvoiceAmount">
        /// The amount for the change order invoice. Defaults to 0 if not specified.
        /// </param>
        /// <param name="index">
        /// An optional parameter representing the index of the current invoice detail being added. Defaults to 0.
        /// </param>
        /// <returns>
        /// A <see cref="PartialViewResult"/> representing the partial view "_AddInvoiceDetail" with the populated model.
        /// If the API call is successful, the view model will be populated with the invoice details and a list of amount or percentage options.
        /// If the API call fails, an empty model with a list of amount or percentage options will be returned.
        /// </returns>
        /// <remarks>
        /// This method makes a POST request to the API endpoint "ChangeOrderInvoice/AddInvoiceDetail" to add the invoice detail.
        /// The method handles any exceptions that may occur and logs error details.
        /// </remarks>
        /// <example>
        /// Example usage:
        /// <code>
        /// var partialView = AddInvoiceDetail(changeOrderId, jobTicketIds, 5000m, 1);
        /// // Returns a PartialViewResult with the "_AddInvoiceDetail" view and a populated model.
        /// </code>
        /// </example>
        public async Task<IActionResult> AddInvoiceDetail(Guid changeOrderId, List<Guid> jobTicketIds, decimal changeOrderInvoiceAmount = 0, decimal index = 0)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ViewBag.Index = Convert.ToInt32(index + 1);
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                AddChangeOrderInvoiceDetailRequestModel addInvoiceDetailRequestModel = new AddChangeOrderInvoiceDetailRequestModel()
                {
                    JobTicketIds = jobTicketIds,
                    ChangeOrderId = changeOrderId,
                    ChangeOrderIdInvoiceAmount = changeOrderInvoiceAmount
                };
                string requestBody = JsonConvert.SerializeObject(addInvoiceDetailRequestModel, Formatting.Indented);
                response = await _apiHelper.PostAsync("ChangeOrderInvoice/AddInvoiceDetail", requestBody, tokenValue);
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderInvoiceDetailViewModel chnageorderInvoiceDetailViewModel = JsonConvert.DeserializeObject<ChangeOrderInvoiceDetailViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    chnageorderInvoiceDetailViewModel.ListOfAmountOrPercentage = CommonMethods.GetEnumLst<AmountOrPercentageEnum>();
                    return PartialView("_AddInvoiceDetail", chnageorderInvoiceDetailViewModel);
                }
                else
                {
                    ChangeOrderInvoiceDetailViewModel chnageOrderInvoiceDetailBlankModel = new ChangeOrderInvoiceDetailViewModel();
                    chnageOrderInvoiceDetailBlankModel.ListOfAmountOrPercentage = CommonMethods.GetEnumLst<AmountOrPercentageEnum>();
                    return PartialView("_AddInvoiceDetail", chnageOrderInvoiceDetailBlankModel);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ChangeOrderInvoice - AddInvoiceDetail  {ex}");
                ChangeOrderInvoiceDetailViewModel projectInvoiceDetailBlankModel = new ChangeOrderInvoiceDetailViewModel();
                projectInvoiceDetailBlankModel.ListOfAmountOrPercentage = CommonMethods.GetEnumLst<AmountOrPercentageEnum>();
                return PartialView("_AddInvoiceDetail", projectInvoiceDetailBlankModel);
            }
        }

        /// <summary>
        /// Retrieves the price and tax information for a specific change order and bid class or item.
        /// </summary>
        /// <param name="changeOrderId">
        /// The unique identifier of the change order.
        /// </param>
        /// <param name="bidClassOrItemId">
        /// The unique identifier of the bid class or item.
        /// </param>
        /// <param name="noOfJobticketCount">
        /// The number of job tickets associated with the change order.
        /// </param>
        /// <returns>
        /// A <see cref="JsonResult"/> containing the API response, which includes price and tax information if the request is successful.
        /// If the request fails, the <see cref="JsonResult"/> will contain an error message.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the API endpoint "ChangeOrderInvoice/GetPriceAndTax" to retrieve the price and tax details.
        /// The method handles any exceptions and logs error details if the request fails.
        /// </remarks>
        /// <example>
        /// Example usage:
        /// <code>
        /// var result = GetPriceAndTax(changeOrderId, bidClassOrItemId, 10);
        /// // Returns a JsonResult containing price and tax information.
        /// </code>
        /// </example>
        public async Task<IActionResult> GetPriceAndTax(Guid changeOrderId, Guid bidClassOrItemId, int noOfJobticketCount)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderInvoice/GetPriceAndTax?changeOrderId=" + changeOrderId + "&bidClassOrItemId=" + bidClassOrItemId + "&noOfJobticketCount=" + noOfJobticketCount, tokenValue);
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

                _logger.LogError($"ChangeOrderInvoice - GetPriceAndTax  {ex}");
                return Json(response);
            }
        }


        /// <summary>
        /// Retrieves the details of a change order invoice for editing based on the provided invoice ID.
        /// </summary>
        /// <param name="id">The ID of the change order invoice to be retrieved.</param>
        /// <returns>
        /// If the retrieval is successful and the invoice data is found:
        /// - Returns a view based on whether the invoice is standalone or not. 
        ///   - For non-standalone invoices, it returns the "EditGenerateInvoice" view.
        /// 
        /// If the retrieval is unsuccessful or an error occurs:
        /// - Returns null if the data is not found.
        /// - Returns a JSON response with an error message and status code in case of an exception.
        /// </returns>
        /// <remarks>
        /// This method sends a GET request to the "ChangeOrderInvoice/GetByIdCombineAndGenerateInvoice" API endpoint to fetch the details of the invoice.
        /// The request is authenticated using a token retrieved from the user's claims.
        /// The response is deserialized into a <see cref="ChangeOrderInvoiceViewModel"/> object.
        /// Depending on the `IsStandalone` property of the view model, it selects the appropriate view for the invoice.
        /// If an exception occurs, an internal server error response is logged and returned.
        /// </remarks>
        public async Task<IActionResult> EditCOInvoice(Guid invoiceId,Guid ChangeOrderId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var tokenValue = _claimsHelper.GetTokenFromClaims(User.Identity as ClaimsIdentity);
                response = await _apiHelper.GetAsync("ChangeOrderInvoice/GetByIdCombineAndGenerateInvoice?id=" + invoiceId, tokenValue);
                ViewBag.ChangeOrderId = ChangeOrderId;
                if (response.Code == (int)HttpStatusCode.OK && response.Data != null)
                {
                    ChangeOrderInvoiceViewModel changeOrderInvoiceViewModel = JsonConvert.DeserializeObject<ChangeOrderInvoiceViewModel>(response.Data.ToString(), new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All });
                    return View("EditInvoice", changeOrderInvoiceViewModel);
                }
                return null;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = ex.Message;

                _logger.LogError($"ProjectInvocie - EditCOInvoice  {ex.Message}");
                return Json(response);
            }
        }
    }
}
