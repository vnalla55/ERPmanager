using Hangfire;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PugPdf.Core;
using Rogue.API.CustomBinding;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using SendGrid;
using Snickler.EFCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Rogue.API.Repository
{
    public interface IProjectRepo
    {
        /// <summary>
        /// Get all not approved project from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetProjects(SearchRequestModel searchRequest);

        /// <summary>
        /// Get all approved project from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetActiveProjects(SearchRequestModel searchRequest);

        /// <summary>
        /// Get dropdown list data like Customer,State,Supervisor,EmployeeTitle,JobClassType,BranchLocation and CustomTaxRates.
        /// </summary>
        /// <returns>
        ///The <see cref="ProjectViewModel"/> object.
        /// </returns>
        ProjectViewModel Add();

        /// <summary>
        /// Get project by perticular project id from database.
        /// </summary>
        /// <param name="projectId">The Project identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetProject(Guid projectId);

        /// <summary>
        /// Insert or update project in database.
        /// </summary>
        /// <param name="request"><see cref="ProjectViewModel"/>The Project model.</param>
        /// <param name="changesMadeBy">The current login user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveProject(ProjectViewModel request, string changesMadeBy);

        /// <summary>
        /// Insert or update project job item under specific project in database.
        /// </summary>
        /// <param name="request"><see cref="ProjectJobItemsViewModel"/>The ProjectJobItems model.</param>
        /// <param name="changesMadeBy">The current login user identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveProjectJobItems(ProjectJobItemsViewModel request, string changesMadeBy);

        /// <summary>
        /// Change project status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and AFENumber identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeApprovedStatus(ApproveRejectProjectViewModel request, Guid adminUserId);

        /// <summary>
        /// Change project customer status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and Project identifier</param>
        /// <param name="adminUserId">User id if user is admin then approve or reject</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeCustomerApprovedStatus(ApproveRejectViewModel request, Guid adminUserId);

        /// <summary>
        /// Change project customer status like approve or reject
        /// </summary>
        /// <param name="request">The <see cref="ApproveRejectViewModel"/> object in status, reject reasion and Project identifier</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ChangeCustomerApprovedStatus(ApproveRejectViewModel request);

        /// <summary>
        /// Adds or edits an employee's details for a specified project. The method calculates the total markup percentage based on project details, and it either retrieves or initializes the details of the project employee based on whether it is in edit or add mode. In edit mode, it compares the current project with a template project (if provided) to determine if certain values should be retained or reset.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project to which the employee is being added or edited.</param>
        /// <param name="detailTableId">The unique identifier of the employee detail record to be edited. If this is an empty GUID, a new employee detail record is created.</param>
        /// <param name="templateProjectId">The unique identifier of a template project to be used for comparison. If this is an empty GUID, no template project is used.</param>
        /// <returns><see cref="ApiResponseModel"/>An ApiResponseModel object containing the result of the operation, including the updated or newly created ProjectEmployeeDetailViewModel.</returns>
        ApiResponseModel AddEditEmployee(Guid projectId, Guid detailTableId, Guid templateProjectId);

        //ApiResponseModel AddEditContractEmployee(Guid projectId, Guid detailTableId, Guid templateProjectId);

        /// <summary>
        /// Adds or edits fleet details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode, otherwise in add mode. It fetches and calculates 
        /// various details related to fleet and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the fleet detail table. If empty, the method operates in add mode.</param>
        /// <param name="templateProjectId">The unique identifier of the template project. Used to compare and determine customer and markup rates.</param>
        /// <returns><see cref="ApiResponseModel"/>An ApiResponseModel containing the fleet details for the project.</returns>
        ApiResponseModel AddEditFleet(Guid projectId, Guid detailTableId, Guid templateProjectId);

        /// <summary>
        /// Adds or edits equipment details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode, otherwise in add mode. It fetches and calculates 
        /// various details related to equipment and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the equipment detail table. If empty, the method operates in add mode.</param>
        /// <param name="templateProjectId">The unique identifier of the template project. Used to compare and determine customer and markup rates.</param>
        /// <returns><see cref="ApiResponseModel"/>An ApiResponseModel containing the equipment details for the project.</returns>
        ApiResponseModel AddEditEquipment(Guid projectId, Guid detailTableId, Guid templateProjectId);

        /// <summary>
        /// Adds or edits haul details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode; otherwise, it operates in add mode. It fetches and calculates 
        /// various details related to haul and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the haul detail table. If empty, the method operates in add mode.</param>
        /// <param name="templateProjectId">The unique identifier of the template project. Used to compare and determine customer and markup rates.</param>
        /// <returns><see cref="ApiResponseModel"/>An ApiResponseModel containing the haul details for the project.</returns>
        ApiResponseModel AddEditHaul(Guid projectId, Guid detailTableId, Guid templateProjectId);

        /// <summary>
        /// Adds or edits service details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode; otherwise, it operates in add mode. It fetches and calculates 
        /// various details related to service and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the service detail table. If empty, the method operates in add mode.</param>
        /// <param name="templateProjectId">The unique identifier of the template project. Used to compare and determine customer and markup rates.</param>
        /// <returns><see cref="ApiResponseModel"/>An ApiResponseModel containing the service details for the project.</returns>
        ApiResponseModel AddEditService(Guid projectId, Guid detailTableId, Guid templateProjectId);

        /// <summary>
        /// Adds or edits material details for a given project. If the detailTableId is not empty, 
        /// the method operates in edit mode; otherwise, it operates in add mode. It fetches and calculates 
        /// various details related to material and vendor information, including markup percentages, 
        /// item descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the material detail table. If empty, the method operates in add mode.</param>
        /// <param name="templateProjectId">The unique identifier of the template project. Used to compare and determine customer and markup rates.</param>
        /// <returns><see cref="ApiResponseModel"/>An ApiResponseModel containing the material details for the project.</returns>
        ApiResponseModel AddEditMaterial(Guid projectId, Guid detailTableId, Guid templateProjectId);

        /// <summary>
        /// Fill item desciption based on vendor
        /// </summary>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <param name="jobTicketCategory">The Ticket category identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillItemDescription(long vendorId, string jobTicketCategory);//Old Code 

        /// <summary>
        /// Get list of Item from item code and UOM based on vendor and job ticket category.
        /// </summary>
        /// <param name="vendorId">The Vendor identifier.</param>
        /// <param name="jobTicketCateogy">The Job Ticket Category Name identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel FillVendorUOM(long vendorId, string jobTicketCateogy);

        /// <summary>
        /// Retrieves the rate for an employee based on a specific project, including the item code, unit of measure (UOM),
        /// and any additional markup applied. It calculates the rate either from the markup or from the customer price sheet,
        /// depending on the project's rate configuration.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which the employee rate is being retrieved.</param>
        /// <param name="employeeId">The unique identifier of the employee for whom the rate is being retrieved.</param>
        /// <param name="itemCodeId">The unique identifier of the item code associated with the rate.</param>
        /// <param name="UOMForCustomerAndVendorId">The unique identifier of the unit of measure for customer and vendor.</param>
        /// <param name="extraMarkup">The additional markup percentage to be applied to the calculated rate.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeRateForProject(Guid projectId, Guid employeeId, Guid itemCodeId, Guid UOMForCustomerAndVendorId, decimal extraMarkup);

        /// <summary>
        /// Retrieves the rate for an item based on a specific project, vendor, and unit of measure (UOM). It calculates the unit price
        /// either from the customer price sheet or from the item price cost information, depending on whether the item is customer-rated.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which the item rate is being retrieved.</param>
        /// <param name="vendorId">The unique identifier of the vendor providing the item.</param>
        /// <param name="assignAssetId">The unique identifier of the asset assignment associated with the item.</param>
        /// <param name="UOMForCustomerAndVendorId">The unique identifier of the unit of measure for customer and vendor.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetItemRateForProject(Guid projectId, long vendorId, Guid assignAssetId, Guid UOMForCustomerAndVendorId);

        /// <summary>
        /// Retrieves and prepares data for adding job items to a project. This includes project-specific details such as profit margin,
        /// overhead rate, and tax rates, as well as lists of bid classes, templates, and options to save as a template.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which job items are being added.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddProjectJobItems(Guid projectId);

        /// <summary>
        /// Retrieves and prepares the list of bid items for a specified project, including project details and associated bid items.
        /// It also checks if the project is saved as a draft and retrieves a list of available templates for the project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which bid items are being retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ProjectBidItemList(Guid projectId);

        /// <summary>
        /// Updates the status of a project based on the provided details. It includes functionality to save the project as a template, 
        /// copy template data to the current project, and update various related details. The method also handles transaction management 
        /// and ensures data integrity through rollback in case of errors.
        /// </summary>
        /// <param name="request">An instance of <see cref="ProjectDetailViewModel"/> containing the project details to be updated.</param>
        /// <param name="updatedBy">The unique identifier of the user performing the update.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel UpdateProjectStatus(ProjectDetailViewModel request, Guid updatedBy, string changesMadeBy);

        /// <summary>
        /// Get project job bit items based on project,bid class,bid item and template
        /// </summary>
        /// <param name="projectId">The Project identifier.</param>
        /// <param name="bidClassId">The Bid Class identifier.</param>
        /// <param name="bidItemId">The Bid Item identifier.</param>
        /// <param name="templateProjectId">The Template Project identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel EditProjectJobItems(Guid projectId, Guid bidClassId, Guid bidItemId, Guid templateProjectId);

        /// <summary>
        /// Load data of existing project template for create or update project.
        /// </summary>
        /// <param name="templateId">The Project Template identifier.</param>
        /// <param name="projectId">The Project identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel LoadProjectTemplate(Guid templateId, Guid projectId);

        /// <summary>
        /// Loads the project task template and project details based on the given template and project IDs.
        /// </summary>
        /// <param name="templateId">The unique identifier of the task template to load.</param>
        /// <param name="projectId">The unique identifier of the current project.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel LoadProjectTaskTemplate(Guid templateId, Guid projectId);

        /// <summary>
        /// Sends a project quotation to the customer via email. The quotation is attached as a PDF file.
        /// </summary>
        /// <param name="request">An instance of <see cref="QuoteOptionsViewModel"/> containing:
        /// <list type="bullet">
        ///     <item>
        ///         <description>ProjectId: The unique identifier of the project for which the quote is being sent.</description>
        ///     </item>
        ///     <item>
        ///         <description>PdfFileBytes: The byte array representing the PDF file of the quotation.</description>
        ///     </item>
        /// </list>
        /// </param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SendQuoteTemplate(QuoteOptionsViewModel request);

        /// <summary>
        /// Retrieves detailed quote information for a specific project, including bid items and their costs.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which the quote details are being retrieved.</param>
        /// <param name="isSubTotalOnly">A boolean value indicating whether to retrieve only subtotal information.</param>
        /// <param name="currentUserName">The name of the current user requesting the quote details.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetQuoteDetail(Guid projectId, bool isSubTotalOnly, string currentUserName);


        /// <summary>
        /// Retrieves detailed quote information for a specific project, including bid items and their costs.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project for which the quote details are being retrieved.</param>
        /// <param name="currentUserName">The name of the current user requesting the quote details.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetSendQuoteDetail(Guid projectId, string currentUserName);




        /// <summary>
        /// Retrieves a list of units of measure for a specified customer.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer for whom units of measure are being retrieved.</param>
        /// <returns>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        List<SelectListItem> GetCustomerUnits(long customerId);

        /// <summary>
        /// Adds automatic fleet details to a project based on the provided employee and other parameters.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project to which fleet details are being added.</param>
        /// <param name="employeeId">The unique identifier of the employee associated with the fleet assets.</param>
        /// <param name="hours">The number of hours for which the fleet assets are being allocated.</param>
        /// <param name="refId">A reference identifier associated with the fleet assets.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel AddAutomaticFleet(Guid projectId, Guid employeeId, int hours, Guid refId);

        /// <summary>
        /// Retrieves customer data along with related lease locations, foremen, counties, and cities based on the provided customer identifier.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer for whom the data is to be retrieved.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetProjectsCustomerData(long customerId);

        /// <summary>
        /// Deletes a job bid along with associated details from various tables if the project is not in a pending state.
        /// </summary>
        /// <param name="jobBidId">The unique identifier of the job bid to be deleted.</param>
        /// <param name="userId">The unique identifier of the user performing the deletion.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel DeleteJobBid(Guid jobBidId, Guid userId);

        /// <summary>
        /// Retrieves the unit price for an item based on the project configuration, vendor information, and customer pricing, including any extra markup.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="vendorId">The unique identifier of the vendor providing the item.</param>
        /// <param name="itemId">The unique identifier of the item.</param>
        /// <param name="vendorUOMId">The unique identifier of the unit of measure used by the vendor for the item.</param>
        /// <param name="customerUOMId">The unique identifier of the unit of measure used by the customer for the item.</param>
        /// <param name="extraMarkup">The percentage of extra markup to apply to the unit price.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUnitPriceForItem(Guid projectId, long vendorId, Guid itemId, Guid vendorUOMId, Guid customerUOMId, decimal extraMarkup);

        /// <summary>
        /// Adds or edits asset details for a given project. If the detailTableId is not empty,
        /// the method operates in edit mode; otherwise, it operates in add mode. It fetches and calculates
        /// various details related to asset and customer information, including markup percentages,
        /// asset descriptions, unit costs, and prices.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <param name="detailTableId">The unique identifier of the asset detail table. If empty, the method operates in add mode.</param>
        /// <param name="TabType">The type of the tab indicating the category of the asset.</param>
        /// <param name="templateProjectId">The unique identifier of the template project. Used to compare and determine customer and markup rates.</param>
        /// <returns><see cref="ApiResponseModel"/>An ApiResponseModel containing the asset details for the project.</returns>
        ApiResponseModel AddEditAsset(Guid projectId, Guid detailTableId, string TabType, Guid templateProjectId);

        /// <summary>
        /// Retrieves the raw unit cost for a specific asset and a list of customer Unit of Measure (UOM) options based on the customer’s price sheet.
        /// </summary>
        /// <param name="assignAssetId">The unique identifier of the asset whose raw unit cost is to be retrieved.</param>
        /// <param name="customerId">The unique identifier of the customer used to find the relevant price sheet for UOM options.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetRawUnitCostForAsset(Guid assignAssetId, long customerId);

        /// <summary>
        /// Calculates the unit price for a specific asset based on the project and customer details, including optional extra markup.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project to which the asset belongs.</param>
        /// <param name="assignAssetId">The unique identifier of the assigned asset for which the unit price is to be calculated.</param>
        /// <param name="customerUOMId">The unique identifier of the customer's unit of measure (UOM) used for price calculation.</param>
        /// <param name="extraMarkup">An optional percentage of extra markup to apply to the unit price.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetUnitPriceForAsset(Guid projectId, Guid assignAssetId, Guid customerUOMId, decimal extraMarkup);

        /// <summary>
        /// Retrieves the customer data including tax information based on the provided customer ID and location details.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer whose data is to be retrieved.</param>
        /// <param name="jobClassTypeId">The unique identifier of the job class type used for tax calculation.</param>
        /// <param name="leaseLocationId">The unique identifier of the lease location used for tax calculation.</param>
        /// <param name="branchLocationId">The unique identifier of the branch location used for tax calculation.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerData(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId);

        /// <summary>
        /// Retrieves the per diem setting details including unit and price information based on the provided per diem ID.
        /// </summary>
        /// <param name="perDiemId">The unique identifier of the per diem setting to retrieve.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeTitleUnitAndPrice(Guid perDiemId);

        /// <summary>
        /// Retrieves the employee title information based on the provided employee ID.
        /// </summary>
        /// <param name="employeeId">The unique identifier of the employee.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetEmployeeTitle(Guid employeeId);

        /// <summary>
        /// Retrieves the list of units of measure (UOM) associated with a customer's price sheet for a specific item code.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer.</param>
        /// <param name="itemCodeId">The optional unique identifier of the item code. If null, retrieves UOMs for all item codes.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerUOM(long customerId, Guid? itemCodeId);

        /// <summary>
        /// Get ItemCode history like insert,update,delete or approve/reject etc. based on history id
        /// </summary>
        /// <param name="historyId">The ItemCodeHistory identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel ViewHistoryDetail(Guid historyId);

        /// <summary>
        /// Retrieves the list of units of measure (UOM) associated with a customer for a specific project and item code.
        /// </summary>
        /// <param name="customerId">The unique identifier of the customer.</param>
        /// <param name="itemCodeId">The optional unique identifier of the item code. If null, retrieves UOMs for all item codes.</param>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetCustomerUOMForEmployee(long customerId, Guid? itemCodeId, Guid projectId);

        /// <summary>
        /// Get all project billigs from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetProjectBilling(SearchRequestModel searchRequest);

        /// <summary>
        /// Retrieves a list of tickets associated with a specific project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetTickets(Guid projectId);

        /// <summary>
        /// Insert or update customer in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerViewModel"/>The Customer model.</param>
        /// <param name="changesMadeBy">Current login user name.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveCustomer(CustomerViewModel request, string changesMadeBy);

        /// <summary>
        /// Insert or update customer foreman in database.
        /// </summary>
        /// <param name="request"><see cref="CustomerForemanViewModel"/>The CustomerForeman model.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SaveCustomerForeman(CustomerForemanViewModel request);

        /// <summary>
        /// Check customer duplicate exist or not in database
        /// </summary>
        /// <param name="customerName">custome name for customer identifier</param>
        /// <param name="customerId">The Customer identifier.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        bool IsDuplicateCustomer(string customerName, long customerId);

        /// <summary>
        /// Check customer foreman duplicate exist or not in database
        /// </summary>
        /// <param name="firstName">The customer foreman first name identifier.</param>
        /// <param name="lastName">The customer last name identifier.</param>
        /// <param name="customerForemanId">The customer foreman identifier.</param>
        /// <returns>if exist then return true else false</returns>
        bool IsDuplicateCustomerForeman(string firstName, string lastName, Guid customerForemanId);

        /// <summary>
        /// Get all bid tickets billed out billigs from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBidTicketsBilledOut(SearchRequestModel searchRequest);

        /// <summary>
        /// Retrieves the billed-out amount and project totals for bid tickets associated with a specific project.
        /// </summary>
        /// <param name="projectId">The unique identifier of the project.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetBidTicketsBilledOutAmount(Guid projectId);

        /// <summary>
        /// Get all invoiced tickets from database
        /// </summary>
        /// <param name="searchRequest"><see cref="SearchRequestModel"/>Search request model include like pagination,filte,sort etc.</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetInvoicedTickets(SearchRequestModel searchRequest);


        /// <summary>
        /// Create invoiced tickets from database
        /// </summary>
        /// <param name="request"><see cref="GetSendQuoteDetailViewModel"/></param>
        /// <param name="currentUserId">Current login user id</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        Task<ApiResponseModel> CreateQuotePdf(GetSendQuoteDetailViewModel request, Guid currentUserId);

        /// <summary>
        /// Send Quote email to customer Email
        /// </summary>
        /// <param name="request"><see cref="GetSendQuoteViewModel"/></param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel SendQuoteEmail(GetSendQuoteViewModel request);

        /// <summary>
        /// Get Quote Customer Approval Information
        /// </summary>
        /// <param name="projectId">Project Identifier</param>
        /// <returns>
        ///The <see cref="ApiResponseModel"/> object.
        /// </returns>
        ApiResponseModel GetQuoteCustomerApprovalData(Guid projectId);
    }

    public class ProjectRepo : IProjectRepo
    {
        private readonly ILogger<ProjectRepo> _logger;
        public RogueDbContext db;
        private readonly IEmailHelper _emailHelper;
        public readonly IHostEnvironment _hostingEnvironment;
        private IWebHostEnvironment _hostEnvironment;
        public readonly IConfiguration _configuration;
        public readonly ICommonRepo _commonRepo;
        private readonly IApprovalsRequestsRepo _ApprovalsRequests;
        private readonly TenantDbContextFactory _tenantDbContextFactory;


        public ProjectRepo(ILogger<ProjectRepo> logger, RogueDbContext _db, IEmailHelper emailHelper, IHostEnvironment hostingEnvironment, IWebHostEnvironment environment, IConfiguration configuration, ICommonRepo commonRepo, IApprovalsRequestsRepo approvalsRequests, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _emailHelper = emailHelper;
            _hostingEnvironment = hostingEnvironment;
            _hostEnvironment = environment;
            _configuration = configuration;
            _commonRepo = commonRepo;
            _ApprovalsRequests = approvalsRequests;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);

        }

        public ApiResponseModel GetProjects(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ProjectListViewModelData projectListViewModelData = new ProjectListViewModelData();
                IQueryable<ProjectListViewModel> projectListViewModel = (from p in db.Project
                                                                         join cst in db.Customer on p.CustomerId equals cst.CustomerId
                                                                         join a in db.CustomerForeman on p.CustomerForemanId equals a.CustomerForemanId into aa
                                                                         from cr in aa.DefaultIfEmpty()
                                                                             //where p.ApprovedStatus != (int)ApprovedStatusEnum.Approved // old condi before send quote
                                                                         where p.CustomerApprovedSatus != (int)ApprovedStatusEnum.Approved // new code
                                                                         orderby p.CreatedDate descending
                                                                         select new ProjectListViewModel()
                                                                         {
                                                                             ProjectId = p.ProjectId,
                                                                             ProjectOrQuoteName = p.ProjectName,
                                                                             CustomerName = cst.CustomerName,
                                                                             ContactPersonName = cr.FirstName + ' ' + cr.LastName,
                                                                             ApprovedStatus = p.ApprovedStatus,
                                                                             ApprovedBy = p.ApprovedBy,
                                                                             RejectReason = p.RejectReason,
                                                                             CustomerReceivedDate = p.CustomerReceiveDate,
                                                                             CustomerApprovedStatus = p.CustomerApprovedSatus,
                                                                             CustomerRejectReason = p.CustomerRejectReason,
                                                                             CustomerQuoteApproverName = p.CustomerQuoteApproverName,
                                                                             CreatedDate = p.CreatedDate,
                                                                             TotalCost = p.TotalRawUnitCost,
                                                                             TotalQuote = p.TotalPriceToCustomer,
                                                                             ProjectType = p.IsRateFromMarkup == true ? "Markup" : "Customer Price Sheet"
                                                                         });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    projectListViewModel = projectListViewModel.ToList().AsQueryable().Where(e => (e.ProjectOrQuoteName != null && e.ProjectOrQuoteName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.CustomerName != null && e.CustomerName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.ContactPersonName != null && e.ContactPersonName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.InvoiceType != null && e.InvoiceType.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                e.TotalCost.ToString().Contains(searchRequest.searchText) ||
                                                e.TotalQuote.ToString().Contains(searchRequest.searchText) ||
                                                (e.ProjectType != null && e.ProjectType.ToString().Contains(searchRequest.searchText))
                                                );
                }
                projectListViewModel = projectListViewModel.ApplyFiltering(searchRequest.request.Filters);
                projectListViewModelData.Total = projectListViewModel.Count();
                projectListViewModel = projectListViewModel.ApplySorting(searchRequest.request.Sorts);
                projectListViewModel = projectListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                projectListViewModelData.Data = projectListViewModel.ToList();
                response.Data = projectListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetProjects - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetActiveProjects(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                ProjectListViewModelData projectListViewModelData = new ProjectListViewModelData();
                IQueryable<ProjectListViewModel> projectListViewModel = (from p in db.Project
                                                                         join cst in db.Customer on p.CustomerId equals cst.CustomerId
                                                                         join a in db.CustomerForeman on p.CustomerForemanId equals a.CustomerForemanId into aa
                                                                         from cr in aa.DefaultIfEmpty()
                                                                         where p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         && p.CustomerApprovedSatus == (int)ApprovedStatusEnum.Approved  // For Send quote in bid quote
                                                                         orderby p.CreatedDate descending
                                                                         select new ProjectListViewModel()
                                                                         {
                                                                             ProjectId = p.ProjectId,
                                                                             ProjectOrQuoteName = p.ProjectName,
                                                                             CustomerName = cst.CustomerName,
                                                                             ContactPersonName = cr.FirstName + ' ' + cr.LastName,
                                                                             ApprovedStatus = p.ApprovedStatus,
                                                                             ApprovedBy = p.ApprovedBy,
                                                                             RejectReason = p.RejectReason,
                                                                             CustomerReceivedDate = p.CustomerReceiveDate,
                                                                             CustomerApprovedStatus = p.CustomerApprovedSatus,
                                                                             CustomerRejectReason = p.CustomerRejectReason,
                                                                             CustomerQuoteApproverName = p.CustomerQuoteApproverName,
                                                                             CreatedDate = p.CreatedDate,
                                                                             TotalCost = p.TotalRawUnitCost,
                                                                             TotalQuote = p.TotalPriceToCustomer,
                                                                             ProjectType = p.IsRateFromMarkup == true ? "Markup" : "Customer Price Sheet",
                                                                             InvoiceType = p.ProjectInvoiceType == 1 ? "Bid Class" : "Bid Item"
                                                                         }); ;
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    projectListViewModel = projectListViewModel.ToList().AsQueryable().Where(e => (e.ProjectOrQuoteName != null && e.ProjectOrQuoteName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.CustomerName != null && e.CustomerName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.ContactPersonName != null && e.ContactPersonName.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                (e.InvoiceType != null && e.InvoiceType.ToLower().Contains(searchRequest.searchText.ToLower())) ||
                                                e.TotalCost.ToString().Contains(searchRequest.searchText) ||
                                                e.TotalQuote.ToString().Contains(searchRequest.searchText) ||
                                                (e.ProjectType != null && e.ProjectType.ToString().Contains(searchRequest.searchText))
                                                );
                }
                projectListViewModel = projectListViewModel.ApplyFiltering(searchRequest.request.Filters);
                projectListViewModelData.Total = projectListViewModel.Count();
                projectListViewModel = projectListViewModel.ApplySorting(searchRequest.request.Sorts);
                projectListViewModel = projectListViewModel.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                projectListViewModelData.Data = projectListViewModel.ToList();
                response.Data = projectListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetProjects - {ex}");
                return null;
            }
        }

        public ProjectViewModel Add()
        {
            try
            {
                ProjectViewModel projectViewModel = new ProjectViewModel();
                projectViewModel.ListOfCustomer = (from cst in db.Customer
                                                   where cst.Status == (int)StatusEnum.Active
                                                   orderby cst.CustomerName
                                                   select new SelectListItem()
                                                   {
                                                       Text = cst.CustomerName,
                                                       Value = cst.CustomerId.ToString(),
                                                   }).ToList();

                projectViewModel.ListOfCustomer.Insert(0, new SelectListItem { Text = "+ Add New Customer", Value = "-1" });

                projectViewModel.ListOfState = (from r in db.StateMaster
                                                where r.Status == (int)StatusEnum.Active
                                                orderby r.StateName ascending
                                                select new SelectListItem()
                                                {
                                                    Text = r.StateName,
                                                    Value = r.StateId.ToString(),
                                                }).ToList();
                //projectViewModel.ListOfCounty = (from cm in db.CountyMaster
                //                                 orderby cm.CountyName
                //                                 select new SelectListItem
                //                                 {
                //                                     Text = cm.CountyName,
                //                                     Value = cm.CountyId.ToString(),
                //                                 }).ToList();
                //projectViewModel.ListOfCity = (from ctm in db.CityMaster
                //                               orderby ctm.CityName
                //                               select new SelectListItem
                //                               {
                //                                   Text = ctm.CityName,
                //                                   Value = ctm.CityId.ToString(),
                //                               }).ToList();
                projectViewModel.ListOfSupervisor = (from u in db.Employee
                                                     join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
                                                     where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
                                                     orderby u.FirstName + ' ' + u.LastName ascending
                                                     select new SelectListItem()
                                                     {
                                                         Text = u.FirstName + ' ' + u.LastName,
                                                         Value = u.ID.ToString(),
                                                     }).ToList();

                projectViewModel.ListOfEmployeeTitle = (from cst in db.EmployeeTitle
                                                        join usr in db.Employee on cst.EmployeeTitleId equals usr.EmployeeTitleId
                                                        where usr.Status == (int)StatusEnum.Active
                                                        where cst.Status == (int)StatusEnum.Active
                                                        orderby cst.EmployeeTitleName
                                                        select new SelectListItem()
                                                        {
                                                            Text = cst.EmployeeTitleName,
                                                            Value = cst.EmployeeTitleId.ToString(),
                                                        }).OrderBy(p => p.Text).Distinct().ToList();
                projectViewModel.ListOfJobClassType = (from jct in db.JobClassType
                                                       where jct.Status == (int)StatusEnum.Active
                                                       orderby jct.JobClassTypeName ascending
                                                       select new SelectListItem()
                                                       {
                                                           Text = jct.JobClassTypeName,
                                                           Value = jct.JobClassTypeId.ToString(),
                                                       }).ToList();
                projectViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                         where bl.Status == (int)StatusEnum.Active
                                                         orderby bl.BranchLocationName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = bl.BranchLocationName,
                                                             Value = bl.BranchId.ToString(),
                                                         }).ToList();
                projectViewModel.ListOfCustomTaxRates = (from ctm in db.CustomTaxRatesMaster
                                                         where ctm.Status == (int)StatusEnum.Active
                                                         orderby ctm.CustomTaxName
                                                         select new SelectListItem()
                                                         {
                                                             Text = ctm.CustomTaxName,
                                                             Value = ctm.Id.ToString()
                                                         }).ToList();


                return projectViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo Add - {ex}");
                return null;
            }
        }

        public ApiResponseModel SaveProject(ProjectViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    if (request.ProjectId != Guid.Empty)
                    {
                        //List<Guid> employeeIds = request.ProjectEmployeeMappingViewModels.Where(p => p.IsUsed == false).Select(p => p.EmployeeId).ToList();
                        //int projectEmployeeDetail = db.ProjectEmployeeDetail.Count(p => p.ProjectId == request.ProjectId && employeeIds.Contains(p.EmployeeId));
                        //if (projectEmployeeDetail > 0)
                        //{
                        //    response.Code = (int)HttpStatusCode.Forbidden;
                        //    response.Message = "Some of the Employee already used in Project.so can not uncheck that employees!";
                        //    return response;
                        //}
                        //int projectContractEmployeeDetail = db.ProjectContractEmployeeDetail.Count(p => p.ProjectId == request.ProjectId && employeeIds.Contains(p.EmployeeId));
                        //if (projectContractEmployeeDetail > 0)
                        //{
                        //    response.Code = (int)HttpStatusCode.Forbidden;
                        //    response.Message = "Some of the Employee already used in Project.so can not uncheck that employees!";
                        //    return response;
                        //}
                    }
                    string actionForHistory = "", savemsg = "";
                    Project project;
                    if (request.ProjectId != Guid.Empty)//Update
                    {
                        project = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId);
                        project.UpdatedBy = request.UpdatedBy;
                        project.UpdatedDate = request.UpdatedDate;
                        project.CustomerApprovedSatus = (int)ApprovedStatusEnum.Pending;
                        db.Entry(project).State = EntityState.Modified;
                        actionForHistory = CommonString.Edited;
                        savemsg = "updated";
                    }
                    else //Insert
                    {
                        project = new Project
                        {
                            ProjectId = Guid.NewGuid(),
                            CreatedBy = request.CreatedBy,
                            CreatedDate = request.CreatedDate,
                        };
                        db.Project.Add(project);
                        actionForHistory = CommonString.Added;
                        savemsg = "created";
                    }
                    string TaxApplicable = db.JobClassType.Where(p => p.JobClassTypeId == request.JobClassTypeId).Select(p => p.TaxApplicable).FirstOrDefault();

                    project.ProjectName = request.ProjectName;
                    project.ProjectNumber = request.ProjectNumber;
                    project.CustomerId = request.CustomerId;
                    project.LeaseLocationId = request.LeaseLocationId;
                    project.IsRateFromMarkup = request.IsMarkupRate;
                    project.CustomerForemanId = request.CustomerRepresentativeId;
                    project.AepartmentNoOrSiteNo = request.AepartmentNoOrSiteNo;
                    project.StartDate = request.StartDate;
                    project.TargetCompleteDate = request.TargetCompleteDate;
                    project.ProfitMarginPercentage = request.ProfitMarginPercentage;
                    project.TaxRatePercentage = request.TaxRatePercentage;
                    project.OverHeadRatePercentage = request.OverHeadRatePercentage;
                    project.BondRatePercentage = request.BondRatePercentage;

                    // If Bid Item found then Pending
                    var projectQuoteBidItems = db.ProjectBidItemDetail.Where(p => p.ProjectId == project.ProjectId).Count();
                    if (projectQuoteBidItems == 0)
                    {
                        project.ApprovedStatus = (int)ApprovedStatusEnum.Draft;
                    }
                    else
                    {
                        project.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                    }

                    project.ApprovedBy = request.ApprovedBy;
                    project.RejectReason = request.RejectReason;
                    project.CustomerRejectReason = request.CustomerRejectReason;
                    project.CustomerReceiveDate = null;
                    project.BranchLocationId = request.BranchLocationId;
                    project.JobClassTypeId = request.JobClassTypeId;
                    project.CustomerSalesTaxTypeId = request.CustomerSalesTaxTypeId;
                    project.CustomTaxRatesId = request.CustomTaxRatesId;
                    project.TaxPercentage = request.TaxPercentage;
                    project.TaxApplicable = TaxApplicable;

                    project.Email = !string.IsNullOrEmpty(request.Email) ? request.Email.ToLower() : request.Email;
                    project.Phone = request.Phone;
                    project.FaxNumber = request.FaxNo;
                    project.SteetAddress = request.StreetAddress;
                    project.StateId = request.StateId;
                    project.CountyId = request.CountyId;
                    project.CityId = request.CityId;
                    project.ZipCode = request.ZipCode;

                    project.CustomerApprovedSatus = (int)ApprovedStatusEnum.Pending;
                    db.SaveChanges();

                    #region Update Customer  FaxNumber
                    Customer Customer = db.Customer.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                    if (Customer != null)
                    {
                        Customer.FaxNumber = request.FaxNo;
                        db.Entry(Customer).State = EntityState.Modified;
                    }
                    #endregion

                    #region Update CustomerForeman FaxNumber 
                    CustomerForeman CustomerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == project.CustomerForemanId);
                    if (CustomerForeman != null)
                    {
                        CustomerForeman.FaxNumber = request.ContactPersonFaxNumber;
                        db.Entry(Customer).State = EntityState.Modified;
                    }
                    #endregion

                    if (request.ProjectId != Guid.Empty)
                    {
                        #region Remove Old Detail Table Entry

                        List<ProjectEmployeeMapping> oldProjectEmployeeMapping = db.ProjectEmployeeMapping.Where(p => p.ProjectId == project.ProjectId).ToList();
                        if (oldProjectEmployeeMapping != null && oldProjectEmployeeMapping.Count > 0)
                        {
                            db.ProjectEmployeeMapping.RemoveRange(oldProjectEmployeeMapping);
                        }

                        List<ProjectSupervisorMapping> oldProjectSupervisorMappingList = db.ProjectSupervisorMapping.Where(p => p.ProjectId == project.ProjectId).ToList();
                        if (oldProjectSupervisorMappingList != null && oldProjectSupervisorMappingList.Count > 0)
                        {
                            db.ProjectSupervisorMapping.RemoveRange(oldProjectSupervisorMappingList);
                        }

                        #endregion

                        #region Old Code Commented
                        //ProjectEmployeeMapping projectEmployeeMapping;
                        //foreach (ProjectEmployeeMappingViewModel employeeId in request.ProjectEmployeeMappingViewModels)
                        //{
                        //    projectEmployeeMapping = new ProjectEmployeeMapping
                        //    {
                        //        MappingId = Guid.NewGuid(),
                        //        ProjectId = project.ProjectId,
                        //        EmployeeId = employeeId.EmployeeId,
                        //        IsUsed = employeeId.IsUsed,
                        //        CreatedDate = request.CreatedDate
                        //    };
                        //    db.ProjectEmployeeMapping.Add(projectEmployeeMapping);
                        //} 
                        #endregion

                        List<ProjectEmployeeMapping> projectEmployeeMappings = request.ProjectEmployeeMappingViewModels.Select(p => new ProjectEmployeeMapping
                        {
                            MappingId = Guid.NewGuid(),
                            ProjectId = project.ProjectId,
                            EmployeeId = p.EmployeeId,
                            IsUsed = p.IsUsed,
                            CreatedDate = request.UpdatedDate,
                            UpdatedDate = request.UpdatedDate
                        }).ToList();
                        if (projectEmployeeMappings != null && projectEmployeeMappings.Count > 0)
                        {
                            db.ProjectEmployeeMapping.AddRange(projectEmployeeMappings);
                        }

                        List<ProjectSupervisorMapping> newprojectSupervisorMapping = request.SupervisorIds.Select(p => new ProjectSupervisorMapping
                        {
                            Id = Guid.NewGuid(),
                            ProjectId = project.ProjectId,
                            SupervisorId = p,
                            CreatedDate = request.UpdatedDate,
                            UpdatedDate = request.UpdatedDate
                        }).ToList();
                        if (newprojectSupervisorMapping != null && newprojectSupervisorMapping.Count > 0)
                        {
                            db.ProjectSupervisorMapping.AddRange(newprojectSupervisorMapping);
                        }

                    }





                    if (request.ProjectId == Guid.Empty) // Do Not Remove This
                    {

                        #region Insert In Detail Table 

                        ProjectEmployeeMapping projectEmployeeMapping;
                        foreach (ProjectEmployeeMappingViewModel employeeId in request.ProjectEmployeeMappingViewModels)
                        {
                            projectEmployeeMapping = new ProjectEmployeeMapping
                            {
                                MappingId = Guid.NewGuid(),
                                ProjectId = project.ProjectId,
                                EmployeeId = employeeId.EmployeeId,
                                IsUsed = employeeId.IsUsed,
                                CreatedDate = request.CreatedDate
                            };
                            db.ProjectEmployeeMapping.Add(projectEmployeeMapping);
                        }

                        #endregion

                        #region Insert In ProjectSupervisorAssignToMapping
                        List<ProjectSupervisorMapping> projectSupervisorMapping = request.SupervisorIds.Select(p => new ProjectSupervisorMapping
                        {
                            Id = Guid.NewGuid(),
                            ProjectId = project.ProjectId,
                            SupervisorId = p,
                            CreatedDate = request.CreatedDate
                        }).ToList();
                        if (projectSupervisorMapping != null && projectSupervisorMapping.Count > 0)
                        {
                            db.ProjectSupervisorMapping.AddRange(projectSupervisorMapping);
                        }

                        #endregion
                    }


                    #region Manage History Table - Inserting Record

                    ProjectHistory projectHistory = new ProjectHistory()
                    {
                        ProjectHistoryId = Guid.NewGuid(),
                        ProjectId = project.ProjectId,
                        EffectDate = request.UpdatedDate.HasValue ? request.UpdatedDate.Value : request.CreatedDate,
                        Action = actionForHistory,
                        ChangesMadeBy = changesMadeBy,
                        Notes = "",
                    };
                    db.ProjectHistory.Add(projectHistory);

                    #endregion

                    db.SaveChanges();
                    transaction.Commit();
                    response.Message = $"Project has been successfully {savemsg}.";
                    response.Data = project.ProjectId;

                    if (projectQuoteBidItems != 0)
                    {
                        _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ProjectQuotesApproval, project.ProjectId.ToString(), request.UpdatedBy.HasValue ? request.UpdatedBy.Value : request.CreatedBy, changesMadeBy, request.ProjectId == Guid.Empty ? false : true);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ProjectRepo SaveProject - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Project {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo SaveProject - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Project {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetProject(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProjectViewModel projectViewModel = (from e in db.Project
                                                     where e.ProjectId == projectId
                                                     select new ProjectViewModel()
                                                     {
                                                         ProjectId = e.ProjectId,
                                                         ProjectNumber = e.ProjectNumber,
                                                         ProjectName = e.ProjectName,
                                                         AepartmentNoOrSiteNo = e.AepartmentNoOrSiteNo,
                                                         CustomerId = e.CustomerId,
                                                         LeaseLocationId = e.LeaseLocationId,
                                                         CustomerRepresentativeId = e.CustomerForemanId,
                                                         StartDate = e.StartDate,
                                                         TargetCompleteDate = e.TargetCompleteDate,
                                                         IsMarkupRate = e.IsRateFromMarkup,
                                                         ProfitMarginPercentage = e.ProfitMarginPercentage,
                                                         TaxRatePercentage = e.TaxRatePercentage,
                                                         OverHeadRatePercentage = e.OverHeadRatePercentage,
                                                         BondRatePercentage = e.BondRatePercentage,
                                                         CreatedBy = e.CreatedBy,
                                                         CreatedDate = e.CreatedDate,
                                                         UpdatedBy = e.UpdatedBy,
                                                         UpdatedDate = e.UpdatedDate,
                                                         ApprovedStatus = e.ApprovedStatus,
                                                         ApprovedBy = e.ApprovedBy,
                                                         RejectReason = e.RejectReason,
                                                         CustomerReceiveDate = e.CustomerReceiveDate,
                                                         CustomerApprovedSatus = e.CustomerApprovedSatus,
                                                         CustomerRejectReason = e.CustomerRejectReason,
                                                         BranchLocationId = e.BranchLocationId,
                                                         JobClassTypeId = e.JobClassTypeId,
                                                         CustomerSalesTaxTypeId = e.CustomerSalesTaxTypeId,
                                                         CustomTaxRatesId = e.CustomTaxRatesId,
                                                         TaxPercentage = e.TaxPercentage,
                                                         Email = e.Email,
                                                         Phone = e.Phone,
                                                         FaxNo = e.FaxNumber,
                                                         StreetAddress = e.SteetAddress,
                                                         StateId = e.StateId,
                                                         CountyId = e.CountyId,
                                                         CityId = e.CityId,
                                                         ZipCode = e.ZipCode
                                                     }).FirstOrDefault();
                if (projectViewModel != null)
                {
                    var customer = db.Customer.Where(p => p.CustomerId == projectViewModel.CustomerId).FirstOrDefault();
                    if (customer != null)
                    {
                        if (string.IsNullOrWhiteSpace(projectViewModel.Email))
                            projectViewModel.Email = customer.Email;
                        if (string.IsNullOrWhiteSpace(projectViewModel.Phone))
                            projectViewModel.Phone = customer.Phone;
                        if (string.IsNullOrWhiteSpace(projectViewModel.FaxNo))
                            projectViewModel.FaxNo = customer.FaxNumber;
                        if (string.IsNullOrWhiteSpace(projectViewModel.StreetAddress))
                            projectViewModel.StreetAddress = customer.Address;
                        if (projectViewModel.StateId == null)
                            projectViewModel.StateId = customer.StateId;
                        if (projectViewModel.CityId == null)
                            projectViewModel.CityId = customer.CityId;
                        if (string.IsNullOrWhiteSpace(projectViewModel.ZipCode))
                            projectViewModel.ZipCode = customer.ZipCode;
                    }
                    //projectViewModel.Email = customer.Email;
                    //projectViewModel.Phone = customer.Phone;
                    //projectViewModel.FaxNo = customer.FaxNumber;
                    //projectViewModel.StreetAddress = customer.Address;
                    //projectViewModel.StateId = customer.StateId;
                    //projectViewModel.CountyId = customer.CountyId;
                    //projectViewModel.CityId = customer.CityId;
                    //projectViewModel.ZipCode = customer.ZipCode;
                    projectViewModel.CustomerName = customer.CustomerName;


                    projectViewModel.ListOfCustomTaxRates = (from ctm in db.CustomTaxRatesMaster
                                                             where ctm.Status == (int)StatusEnum.Active
                                                             orderby ctm.CustomTaxName
                                                             select new SelectListItem()
                                                             {
                                                                 Text = ctm.CustomTaxName,
                                                                 Value = ctm.Id.ToString()
                                                             }).ToList();

                    projectViewModel.ProjectHistoryViewModels = (from ph in db.ProjectHistory
                                                                 where ph.ProjectId == projectViewModel.ProjectId
                                                                 orderby ph.EffectDate descending
                                                                 select new ProjectHistoryViewModel()
                                                                 {
                                                                     ProjectHistoryId = ph.ProjectHistoryId,
                                                                     ProjectId = ph.ProjectId,
                                                                     EffectDate = ph.EffectDate,
                                                                     Action = ph.Action,
                                                                     ChangesMadeBy = ph.ChangesMadeBy,
                                                                     Notes = ph.Notes
                                                                 }).ToList();
                    projectViewModel.ListOfCustomer = (from cst in db.Customer
                                                       where cst.Status == (int)StatusEnum.Active
                                                       orderby cst.CustomerName
                                                       select new SelectListItem()
                                                       {
                                                           Text = cst.CustomerName,
                                                           Value = cst.CustomerId.ToString(),
                                                       }).ToList();
                    projectViewModel.ListOfCustomer.Insert(0, new SelectListItem { Text = "+ Add New Customer", Value = "-1" });

                    projectViewModel.ListOfLeaseLocation = (from ll in db.LeaseLocation
                                                            where ll.Status == (int)StatusEnum.Active
                                                            && ll.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                            && ll.CustomerId == projectViewModel.CustomerId
                                                            orderby ll.LeaseLocationName
                                                            select new SelectListItem()
                                                            {
                                                                Text = ll.LeaseLocationName,
                                                                Value = ll.LeaseLocationId.ToString(),
                                                            }).ToList();

                    projectViewModel.ListOfState = (from lm in db.StateMaster
                                                    orderby lm.StateName
                                                    select new SelectListItem
                                                    {
                                                        Text = lm.StateName,
                                                        Value = lm.StateId.ToString(),
                                                    }).ToList();
                    projectViewModel.ListOfCounty = (from cm in db.CountyMaster
                                                     orderby cm.CountyName
                                                     where cm.StateId == projectViewModel.StateId
                                                     select new SelectListItem
                                                     {
                                                         Text = cm.CountyName,
                                                         Value = cm.CountyId.ToString(),
                                                     }).ToList();
                    projectViewModel.ListOfCity = (from ctm in db.CityMaster
                                                   orderby ctm.CityName
                                                   where ctm.CountyId == projectViewModel.CountyId
                                                   select new SelectListItem
                                                   {
                                                       Text = ctm.CityName,
                                                       Value = ctm.CityId.ToString(),
                                                   }).ToList();
                    projectViewModel.ListOfJobClassType = (from jct in db.JobClassType
                                                           where jct.Status == (int)StatusEnum.Active
                                                           orderby jct.JobClassTypeName ascending
                                                           select new SelectListItem()
                                                           {
                                                               Text = jct.JobClassTypeName,
                                                               Value = jct.JobClassTypeId.ToString(),
                                                           }).ToList();

                    projectViewModel.ListOfBranchLocation = (from bl in db.BranchLocation
                                                             where bl.Status == (int)StatusEnum.Active
                                                             orderby bl.BranchLocationName ascending
                                                             select new SelectListItem()
                                                             {
                                                                 Text = bl.BranchLocationName,
                                                                 Value = bl.BranchId.ToString(),
                                                             }).ToList();
                    projectViewModel.ListOfCustomerRepresentative = (from cst in db.CustomerForeman
                                                                     where cst.Status == (int)StatusEnum.Active
                                                                     && cst.CustomerId == projectViewModel.CustomerId
                                                                     orderby cst.FirstName + ' ' + cst.LastName
                                                                     select new SelectListItem()
                                                                     {
                                                                         Text = cst.FirstName + ' ' + cst.LastName,
                                                                         Value = cst.CustomerForemanId.ToString().ToLower(),
                                                                     }).ToList();
                    projectViewModel.ListOfCustomerRepresentative.Insert(0, new SelectListItem { Text = "+ Add New Customer Representative", Value = "-1" });
                    projectViewModel.ListOfSupervisor = (from u in db.Employee
                                                         join et in db.EmployeeTitle on u.EmployeeTitleId equals et.EmployeeTitleId
                                                         where u.Status == (int)StatusEnum.Active && et.IsSupervisor == true
                                                         orderby u.FirstName + ' ' + u.LastName ascending
                                                         select new SelectListItem()
                                                         {
                                                             Text = u.FirstName + ' ' + u.LastName,
                                                             Value = u.ID.ToString(),
                                                         }).ToList();

                    projectViewModel.SupervisorIds = (from am in db.ProjectSupervisorMapping
                                                      where am.ProjectId == projectViewModel.ProjectId
                                                      select am.SupervisorId).ToList();
                    foreach (Guid selectedValue in projectViewModel.SupervisorIds)
                    {
                        foreach (SelectListItem item in projectViewModel.ListOfSupervisor)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }
                    projectViewModel.ListOfEmployeeTitle = (from cst in db.EmployeeTitle
                                                            join usr in db.Employee on cst.EmployeeTitleId equals usr.EmployeeTitleId
                                                            where usr.Status == (int)StatusEnum.Active
                                                            where cst.Status == (int)StatusEnum.Active
                                                            orderby cst.EmployeeTitleName
                                                            select new SelectListItem()
                                                            {
                                                                Text = cst.EmployeeTitleName,
                                                                Value = cst.EmployeeTitleId.ToString(),
                                                            }).OrderBy(p => p.Text).Distinct().ToList();

                    projectViewModel.EmployeeTitleId = (from am in db.ProjectEmployeeMapping
                                                        join user in db.Employee on am.EmployeeId equals user.ID
                                                        join empt in db.EmployeeTitle on user.EmployeeTitleId equals empt.EmployeeTitleId
                                                        where am.ProjectId == projectViewModel.ProjectId
                                                        select empt.EmployeeTitleId).ToList();

                    foreach (Guid selectedValue in projectViewModel.EmployeeTitleId)
                    {
                        foreach (SelectListItem item in projectViewModel.ListOfEmployeeTitle)
                        {
                            if (selectedValue.ToString() == item.Value.ToLower())
                                item.Selected = true;
                        }
                    }

                    projectViewModel.ProjectEmployeeMappingViewModels = (from pem in db.ProjectEmployeeMapping
                                                                         join usr in db.Employee on pem.EmployeeId equals usr.ID
                                                                         join pet in db.EmployeeTitle on usr.EmployeeTitleId equals pet.EmployeeTitleId
                                                                         where pem.ProjectId == projectViewModel.ProjectId
                                                                         select new ProjectEmployeeMappingViewModel()
                                                                         {
                                                                             MappingId = pem.MappingId,
                                                                             ProjectId = pem.ProjectId,
                                                                             EmployeeId = pem.EmployeeId,
                                                                             EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                                             IsUsed = pem.IsUsed,
                                                                             EmployeeTitleId = pet.EmployeeTitleId,
                                                                             EmployeeTitleName = pet.EmployeeTitleName
                                                                         }).ToList();
                    List<ProjectEmployeeMappingViewModel> emplist = new List<ProjectEmployeeMappingViewModel>();
                    foreach (var item in projectViewModel.ProjectEmployeeMappingViewModels.GroupBy(p => p.EmployeeTitleId))
                    {
                        var Employees = db.Employee.Where(p => p.EmployeeTitleId == item.FirstOrDefault().EmployeeTitleId && p.Status == (int)StatusEnum.Active).ToList();
                        ProjectEmployeeMappingViewModel mappingViewModel = new ProjectEmployeeMappingViewModel();
                        mappingViewModel.ProjectId = item.FirstOrDefault().ProjectId;
                        mappingViewModel.MappingId = item.FirstOrDefault().MappingId;
                        mappingViewModel.EmployeeTitleId = item.FirstOrDefault().EmployeeTitleId;
                        mappingViewModel.EmployeeTitleName = item.FirstOrDefault().EmployeeTitleName;
                        mappingViewModel.EmployeeId = item.FirstOrDefault().EmployeeId;
                        mappingViewModel.EmployeeName = item.FirstOrDefault().EmployeeName;
                        mappingViewModel.IsUsed = item.FirstOrDefault().IsUsed;
                        foreach (var emp in Employees)
                        {
                            mappingViewModel.EmployeeList.Add(new EmployeeViewModel
                            {
                                EmployeeId = emp.ID,
                                EmployeeName = emp.FirstName + ' ' + emp.LastName,
                                EmployeeTitleId = item.FirstOrDefault().EmployeeTitleId,
                                ProjectId = item.FirstOrDefault().ProjectId,
                                MappingId = item.FirstOrDefault().MappingId,
                                IsUsed = db.ProjectEmployeeMapping.FirstOrDefault(p => p.ProjectId == item.FirstOrDefault().ProjectId && p.EmployeeId == emp.ID)?.IsUsed ?? false
                            });
                        }
                        emplist.Add(mappingViewModel);
                    }
                    projectViewModel.ProjectEmployeeMappingViewModels = emplist;

                    response.Data = projectViewModel;
                    response.Message = $"Get Project Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetProject - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get Project failed.";
            }
            return response;
        }

        public ApiResponseModel ChangeApprovedStatus(ApproveRejectProjectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<JTApprovedModel> jtmvLst = new List<JTApprovedModel>();

                foreach (var itemId in request.IdSList)
                {
                    JTApprovedModel jtmv = new JTApprovedModel();

                    Project po = db.Project.FirstOrDefault(p => p.ProjectId == itemId);

                    var projectQuoteBidItems = db.ProjectBidItemDetail.Where(p => p.ProjectId == itemId).Count();

                    if (po.TotalRawUnitCost <= 0) // totalCost
                    {
                        jtmv.Id = itemId;
                        jtmv.Name = po.ProjectName;
                        jtmv.Status = 3;
                        jtmv.Code = 403;
                        jtmv.Message = "The total cost of bid quote must be greater than zero for approval.";

                        response.Data = jtmv;
                        jtmvLst.Add(response.Data);
                    }
                    else if (projectQuoteBidItems <= 0) // Bid Item
                    {
                        jtmv.Id = itemId;
                        jtmv.Name = po.ProjectName;
                        jtmv.Status = 3;
                        jtmv.Code = 403;
                        jtmv.Message = "Bid Quote needs to have at least 1 Bid Item for approval.";

                        response.Data = jtmv;
                        jtmvLst.Add(response.Data);
                    }
                    else
                    {
                        ApproveRejectViewModel arvm = new ApproveRejectViewModel();
                        arvm.Id = itemId;
                        arvm.ApprovedStatus = request.ApprovedStatus;
                        arvm.RejectReason = request.RejectReason;
                        arvm.NewId = request.ProjectInvoiceType;

                        response = _ApprovalsRequests.ChangeApprovedStatus(arvm, adminUserId, CommonString.ProjectQuotesApproval, true);

                        jtmv.Id = itemId;
                        jtmv.Name = po.ProjectName;
                        jtmv.Status = (response.Code == 404 || response.Code == 403) ? 3 : response.Code == 500 ? 5 : 1;
                        jtmv.Code = response.Code;
                        jtmv.Message = response.Message;

                        response.Data = jtmv;
                        jtmvLst.Add(response.Data);
                    }
                }
                response.Data = jtmvLst;
                response.Code = (int)HttpStatusCode.OK;
                ////UserModel userRequiredInfo = (from a in db.Users
                ////                              where a.Status == (int)StatusEnum.Active
                ////                               && a.ID == adminUserId
                ////                              select new UserModel
                ////                              {
                ////                                  FullName = a.FirstName + ' ' + a.LastName,
                ////                                  userRoles = (from ua in db.UserRoleMapping
                ////                                               join r in db.Role on ua.RoleId equals r.RoleId
                ////                                               where ua.UserId == adminUserId
                ////                                               select r.RoleName
                ////                                                                ).ToList(),
                ////                              }).FirstOrDefault();
                ////if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////    return response;
                ////}
                //////if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //////{
                ////Project project = db.Project.FirstOrDefault(p => p.ProjectId == request.Id);
                ////if (project != null)
                ////{
                ////    var projectQuoteBidItems = db.ProjectBidItemDetail.Where(p => p.ProjectId == project.ProjectId).Count();
                ////    if (projectQuoteBidItems <= 0)
                ////    {
                ////        response.Message = "Project Quote needs to have at least 1 Bid Item for approval.";
                ////        response.Code = (int)HttpStatusCode.Forbidden;
                ////        return response;
                ////    }

                ////    project.ApprovedStatus = request.ApprovedStatus;
                ////    project.ApprovedBy = userRequiredInfo.FullName;
                ////    project.RejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                ////    project.ProjectInvoiceType = request.ProjectInvoiceType;
                ////    db.Entry(project).State = EntityState.Modified;

                ////    #region Manage History Table - Inserting Record

                ////    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                ////    ProjectHistory projectHistory = new ProjectHistory()
                ////    {
                ////        ProjectHistoryId = Guid.NewGuid(),
                ////        ProjectId = project.ProjectId,
                ////        EffectDate = DateTime.Now,
                ////        Action = approvedStatusText,
                ////        ChangesMadeBy = userRequiredInfo.FullName,
                ////        Notes = string.Empty,
                ////    };
                ////    db.ProjectHistory.Add(projectHistory);

                ////    #endregion

                ////    db.SaveChanges();
                ////    response.Message = $"Project status changed to {approvedStatusText} successfully.";
                ////    response.Data = project.ProjectId;

                ////    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ProjectsQuotes.html";
                ////    string readdata = File.ReadAllText(path);
                ////    var body = "";
                ////    string replaceReason = Regex.Replace(readdata, "@ProjectsQuotes_Review", approvedStatusText);

                ////    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                ////    {
                ////        var approved = " The Projects Quote <b>" + project.ProjectName + "(" + project.ProjectNumber + ")" + "</b> is approved by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", approved);
                ////    }
                ////    else
                ////    {
                ////        string rejectReason = request.RejectReason;
                ////        var rejected = " The Projects Quote <b>" + project.ProjectName + "(" + project.ProjectNumber + ")" + "</b> is rejected because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                ////        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                ////    }

                ////    string subject = "Projects Quote Review";
                ////    var review = db.EmailNoticeRecipients.Where(p => p.Action == "ProjectsQuotes").Select(p => p.Emails).FirstOrDefault();
                ////    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                ////    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                ////    //SendEmail(review, subject, body, "Rogue Energy Service");
                ////}
                ////else
                ////{
                ////    response.Message = CommonString.NoRecordFound;
                ////    response.Code = (int)HttpStatusCode.NotFound;
                ////}
                //////}
                //////else
                //////{
                //////    response.Message = "Only Admin User can approve or reject the Project or Quote.";
                //////    response.Code = (int)HttpStatusCode.Forbidden;
                //////}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo ChangeApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }
        public void SendEmail(string review, string subject, string body, string title)
        {
            _emailHelper.SendEmail(review, subject, body, title);
        }
        public ApiResponseModel AddEditEmployee(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //string additionalMarkUp = "";
                decimal totalMarkupPer = 0;
                ProjectEmployeeDetailViewModel projectEmployeeDetailViewModel;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templateProjectId != Guid.Empty)
                    {
                        Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
                        if (project.CustomerId == templateProject.CustomerId)
                        {
                            isSameCustomer = true;
                            if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }
                    projectEmployeeDetailViewModel = new ProjectEmployeeDetailViewModel();
                    projectEmployeeDetailViewModel = (from pem in db.ProjectEmployeeDetail
                                                      join usr in db.Employee on pem.EmployeeId equals usr.ID
                                                      join a in db.EmployeeTitle on pem.EmployeeTitleId equals a.EmployeeTitleId into aa
                                                      from title in aa.DefaultIfEmpty()
                                                      join b in db.UOMforCustomerAndVendor on pem.UOMForCustomerAndVendorId equals b.Id into bb
                                                      from uomcv in bb.DefaultIfEmpty()
                                                      where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                      //join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
                                                      //from uom in cc.DefaultIfEmpty()
                                                      //where pem.ProjectId == projectId && pem.Id == detailTableId
                                                      join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                      from uomt in ff.DefaultIfEmpty()
                                                      where pem.Id == detailTableId
                                                      select new ProjectEmployeeDetailViewModel
                                                      {
                                                          Id = pem.Id,
                                                          EmployeeId = pem.EmployeeId,
                                                          EmployeeTitleId = pem.EmployeeTitleId,
                                                          EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                          ExtraMarkupPercentage = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.ExtraMarkupPercentage : 0,
                                                          //AdditionalMarkup = additionalMarkUp,
                                                          AdditionalMarkupPercentage = pem.AdditionalMarkupPercentage,
                                                          EmployeeTitleName = title.EmployeeTitleName,
                                                          Hours = pem.Hours,
                                                          ProjectId = pem.ProjectId,
                                                          UOMForCustomerAndVendorId = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.UOMForCustomerAndVendorId : null,
                                                          RateTypeName = isSameCustomer && isRateFromMarkUpSameInBoth == true ? uomcv.UnitOfMeasureName : null,
                                                          RawUnitCost = pem.RawUnitCost,
                                                          TotalCost = pem.TotalCost,
                                                          UnitPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.UnitPrice : 0,
                                                          TotalPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.TotalPrice : 0,
                                                          RefId = pem.RefId,
                                                          ItemCodeId = pem.ItemCodeId == null ? pem.PerDiemSettingId : pem.ItemCodeId,
                                                          IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.IsTaxApply : false,
                                                          TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.TaxAmount : 0,
                                                          AdditionalCost = pem.AdditionalCost,
                                                          isPerDiemSetting = pem.PerDiemSettingId == null ? false : true,
                                                          SubTotal = pem.SubTotal,
                                                          UOMType = uomt.MeasureTypeName
                                                      }).FirstOrDefault();

                    if (project.IsRateFromMarkup || project == null)
                    {
                        projectEmployeeDetailViewModel.ListOfRateType = (from uomcv in db.UOMforCustomerAndVendor
                                                                         where (uomcv.UnitOfMeasureName.ToLower() == "daily" || uomcv.UnitOfMeasureName.ToLower() == "hourly")
                                                                         && uomcv.Status == (int)StatusEnum.Active
                                                                         && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                         orderby uomcv.CreatedDate
                                                                         select new SelectListItem()
                                                                         {
                                                                             Text = uomcv.UnitOfMeasureName,
                                                                             Value = uomcv.Id.ToString(),
                                                                         }).ToList();
                    }
                    else
                    {
                        var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == project.CustomerId).CustomerPriceSheetId;
                        projectEmployeeDetailViewModel.ListOfRateType = (from cpd in db.CustomerPriceSheetDetail
                                                                         join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                                                         from uom in aa.DefaultIfEmpty()
                                                                         where uom.Status == (int)StatusEnum.Active
                                                                         && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                         //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         && cpd.CustomerPriceSheetId == customerPriceSheetid
                                                                         && cpd.IsDeleted == false && cpd.ItemCodeId == projectEmployeeDetailViewModel.ItemCodeId
                                                                         select new SelectListItem()
                                                                         {
                                                                             Text = uom.UnitOfMeasureName,
                                                                             Value = uom.Id.ToString(),
                                                                         }).ToList();
                    }
                }
                else  //Add Mode
                {
                    projectEmployeeDetailViewModel = new ProjectEmployeeDetailViewModel
                    {
                        Hours = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    projectEmployeeDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + projectEmployeeDetailViewModel.ExtraMarkupPercentage;
                    //projectEmployeeDetailViewModel.AdditionalMarkup = additionalMarkUp;
                    projectEmployeeDetailViewModel.RefId = Guid.NewGuid();
                }
                #region Common Code for AddEdit Mode
                projectEmployeeDetailViewModel.ListOfEmployee = (from ic in db.ProjectEmployeeMapping
                                                                 join emp in db.Employee on ic.EmployeeId equals emp.ID
                                                                 where emp.Status == (int)StatusEnum.Active
                                                                 where ic.ProjectId == projectId //&& emp.IsContractor == "No"
                                                                 && ic.IsUsed == true
                                                                 orderby emp.FirstName + ' ' + emp.LastName
                                                                 select new SelectListItem()
                                                                 {
                                                                     Text = emp.FirstName + ' ' + emp.LastName,
                                                                     Value = ic.EmployeeId.ToString(),
                                                                 }).ToList();
                //projectEmployeeDetailViewModel.ListOfEmployeeTitle = (from r in db.EmployeeTitle
                //                                                      where r.Status == (int)StatusEnum.Active
                //                                                      orderby r.EmployeeTitleName ascending
                //                                                      select new SelectListItem()
                //                                                      {
                //                                                          Text = r.EmployeeTitleName,
                //                                                          Value = r.EmployeeTitleId.ToString(),
                //                                                      }).ToList();
                #region old Code
                //projectEmployeeDetailViewModel.ListOfEmployeeTitle = (from i in db.ItemCode
                //                                                      join ic in db.ItemCategory on i.ItemCategoryId equals ic.ItemCategoryId
                //                                                      where ic.Status == (int)StatusEnum.Active && ic.ItemCategoryName.ToLower() == "employee"
                //                                                      where i.ApprovedStatus == (int)ApprovedStatusEnum.Approved && i.Status == (int)StatusEnum.Active
                //                                                      orderby i.ItemDescription ascending
                //                                                      select new SelectListItem()
                //                                                      {
                //                                                          Text = i.ItemDescription,
                //                                                          Value = i.ItemCodeId.ToString()
                //                                                      }).ToList(); 
                #endregion
                CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                if (customerPriceSheet != null)
                {
                    projectEmployeeDetailViewModel.ListOfEmployeeTitle = (from cpd in db.CustomerPriceSheetDetail
                                                                          join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                                                                          join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId
                                                                          //join cls in db.ItemClass on cpd.ItemClassId equals cls.ItemClassId
                                                                          join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
                                                                          //join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                                          //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                          where cpd.IsDeleted == false && ic.ItemCategoryName.ToLower() == "employee" &&
                                                                          itm.ApprovedStatus == (int)ApprovedStatusEnum.Approved && itm.Status == (int)StatusEnum.Active
                                                                          && cp.CustomerId == project.CustomerId
                                                                          select new ProjectEmployeeCustomViewModel()
                                                                          {
                                                                              Text = itm.ItemDescription,
                                                                              Value = itm.ItemCodeId.ToString(),
                                                                              IsPerDiemSetting = false
                                                                          }).Distinct().ToList();


                    //projectEmployeeDetailViewModel.ListOfEmployeeTitle = (from cpd in db.CustomerPriceSheetDetail
                    //                                                      join cp in db.CustomerPriceSheet on cpd.CustomerPriceSheetId equals cp.CustomerPriceSheetId
                    //                                                      join ic in db.ItemCategory on cpd.ItemCategoryId equals ic.ItemCategoryId
                    //                                                      join cls in db.ItemClass on cpd.ItemClassId equals cls.ItemClassId
                    //                                                      join itm in db.ItemCode on cpd.ItemCodeId equals itm.ItemCodeId
                    //                                                      join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                    //                                                      where cpd.IsDeleted == false && ic.ItemCategoryName.Trim().ToLower() == "employee"
                    //                                                      && cp.CustomerId == project.CustomerId
                    //                                                      select new ProjectEmployeeCustomViewModel()
                    //                                                      {
                    //                                                          Text = itm.ItemDescription,
                    //                                                          Value = itm.ItemCodeId.ToString(),
                    //                                                          IsPerDiemSetting = false
                    //                                                      }).Distinct().ToList();

                    List<ProjectEmployeeCustomViewModel> ListOfEmployeeTitle = (from e in db.PerDiemSetting
                                                                                where e.Status != (int)StatusEnum.Deleted && e.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                                e.CustomerId == project.CustomerId
                                                                                select new ProjectEmployeeCustomViewModel()
                                                                                {
                                                                                    Text = e.Name,
                                                                                    Value = e.Id.ToString(),
                                                                                    IsPerDiemSetting = true
                                                                                }).ToList();

                    projectEmployeeDetailViewModel.ListOfEmployeeTitle.AddRange(ListOfEmployeeTitle);
                }
                //projectEmployeeDetailViewModel.ListOfRateType = GetCustomerUnits(project.CustomerId);
                projectEmployeeDetailViewModel.IsRateFromMarkup = project.IsRateFromMarkup;
                #endregion
                projectEmployeeDetailViewModel.TaxApplicable = project.TaxApplicable;
                response.Data = projectEmployeeDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddEditEmployee - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                if (detailTableId != Guid.Empty)  //Edit Mode
                    response.Message = $"Edit Employee failed.";
                else
                    response.Message = $"Add Employee failed.";
            }
            return response;
        }

        #region Now Contract Employee is In Employee Tab =>Commented Code To Remove
        //public ApiResponseModel AddEditContractEmployee(Guid projectId, Guid detailTableId, Guid templateProjectId)
        //{
        //    ApiResponseModel response = new ApiResponseModel();
        //    try
        //    {
        //        //string additionalMarkUp = "";
        //        decimal totalMarkupPer = 0;
        //        ProjectContractEmployeeDetailViewModel projectContractEmployeeDetailViewModel;
        //        Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
        //        if (project != null)
        //        {
        //            totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
        //            //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
        //        }
        //        if (detailTableId != Guid.Empty)  //Edit Mode
        //        {
        //            bool isSameCustomer = false;
        //            bool isRateFromMarkUpSameInBoth = false;
        //            if (templateProjectId != Guid.Empty)
        //            {
        //                Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
        //                if (project.CustomerId == templateProject.CustomerId)
        //                {
        //                    isSameCustomer = true;
        //                    if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
        //                    {
        //                        isRateFromMarkUpSameInBoth = true;
        //                    }
        //                }
        //            }
        //            else // Because The Default Current Project Prices Loaded so  
        //            {
        //                isSameCustomer = true;
        //                isRateFromMarkUpSameInBoth = true;
        //            }

        //            projectContractEmployeeDetailViewModel = new ProjectContractEmployeeDetailViewModel();
        //            //projectContractEmployeeDetailViewModel = (from pem in db.ProjectContractEmployeeDetail
        //            //                                          join usr in db.Users on pem.EmployeeId equals usr.ID
        //            //                                          join a in db.EmployeeTitle on pem.EmployeeTitleId equals a.EmployeeTitleId into aa
        //            //                                          from title in aa.DefaultIfEmpty()
        //            //                                          join b in db.UOMforCustomerAndVendor on pem.UOMForCustomerAndVendorId equals b.Id into bb
        //            //                                          from uomcv in bb.DefaultIfEmpty()
        //            //                                          where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
        //            //                                          //join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
        //            //                                          //from uom in cc.DefaultIfEmpty()
        //            //                                          //where pem.ProjectId == projectId && pem.Id == detailTableId
        //            //                                          where pem.Id == detailTableId
        //            //                                          select new ProjectContractEmployeeDetailViewModel
        //            //                                          {
        //            //                                              Id = pem.Id,
        //            //                                              EmployeeId = pem.EmployeeId,
        //            //                                              EmployeeName = usr.FirstName + ' ' + usr.LastName,
        //            //                                              ExtraMarkupPercentage = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.ExtraMarkupPercentage : 0,
        //            //                                              //AdditionalMarkup = additionalMarkUp,
        //            //                                              AdditionalMarkupPercentage = pem.AdditionalMarkupPercentage,
        //            //                                              EmployeeTitleId = pem.EmployeeTitleId,
        //            //                                              EmployeeTitleName = title.EmployeeTitleName,
        //            //                                              Hours = pem.Hours,
        //            //                                              ProjectId = pem.ProjectId,
        //            //                                              UOMForCustomerAndVendorId = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.UOMForCustomerAndVendorId : null,
        //            //                                              RateTypeName = isSameCustomer && isRateFromMarkUpSameInBoth == true ? uomcv.UnitOfMeasureName : null,
        //            //                                              RawUnitCost = pem.RawUnitCost,
        //            //                                              TotalCost = pem.TotalCost,
        //            //                                              UnitPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.UnitPrice : 0,
        //            //                                              TotalPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? pem.TotalPrice : 0,
        //            //                                              RefId = pem.RefId
        //            //                                          }).FirstOrDefault();
        //        }
        //        else  //Add Mode
        //        {
        //            projectContractEmployeeDetailViewModel = new ProjectContractEmployeeDetailViewModel
        //            {
        //                Hours = 0,
        //                RawUnitCost = 0,
        //                TotalCost = 0,
        //                UnitPrice = 0,
        //                TotalPrice = 0,
        //                ExtraMarkupPercentage = 0
        //            };
        //            projectContractEmployeeDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + projectContractEmployeeDetailViewModel.ExtraMarkupPercentage;
        //            //projectContractEmployeeDetailViewModel.AdditionalMarkup = additionalMarkUp;
        //            projectContractEmployeeDetailViewModel.RefId = Guid.NewGuid();
        //        }
        //        #region Common Code for AddEdit Mode
        //        projectContractEmployeeDetailViewModel.ListOfEmployee = (from ic in db.ProjectEmployeeMapping
        //                                                                 join emp in db.Users on ic.EmployeeId equals emp.ID
        //                                                                 where emp.Status == (int)StatusEnum.Active
        //                                                                 where ic.ProjectId == projectId && emp.IsContractor == "Yes"
        //                                                                 && ic.IsUsed == true
        //                                                                 orderby emp.FirstName + ' ' + emp.LastName
        //                                                                 select new SelectListItem()
        //                                                                 {
        //                                                                     Text = emp.FirstName + ' ' + emp.LastName,
        //                                                                     Value = ic.EmployeeId.ToString(),
        //                                                                 }).ToList();
        //        projectContractEmployeeDetailViewModel.ListOfEmployeeTitle = (from r in db.EmployeeTitle
        //                                                                      where r.Status == (int)StatusEnum.Active
        //                                                                      orderby r.EmployeeTitleName ascending
        //                                                                      select new SelectListItem()
        //                                                                      {
        //                                                                          Text = r.EmployeeTitleName,
        //                                                                          Value = r.EmployeeTitleId.ToString(),
        //                                                                      }).ToList();
        //        projectContractEmployeeDetailViewModel.ListOfRateType = GetCustomerUnits(project.CustomerId);
        //        projectContractEmployeeDetailViewModel.IsRateFromMarkup = project.IsRateFromMarkup;
        //        #endregion

        //        response.Data = projectContractEmployeeDetailViewModel;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"ProjectRepo AddEditContractEmployee - {ex}");
        //        response.Code = (int)HttpStatusCode.InternalServerError;
        //        response.Message = $"AddEditContractEmployee failed.";
        //    }
        //    return response;
        //} 
        #endregion

        public ApiResponseModel AddEditFleet(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //string additionalMarkUp = "";
                decimal totalMarkupPer = 0;
                ProjectFleetDetailViewModel projectFleetDetailViewModel;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templateProjectId != Guid.Empty)
                    {
                        Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
                        if (project.CustomerId == templateProject.CustomerId)
                        {
                            isSameCustomer = true;
                            if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    projectFleetDetailViewModel = new ProjectFleetDetailViewModel();
                    //projectFleetDetailViewModel = (from pem in db.ProjectFleetDetail
                    //                                   //join itm in db.ItemCode on pem.ItemCodeId equals itm.ItemCodeId
                    //                                   // join rt in db.EmployeeChargesType on pem.RateTypeId equals rt.EmployeeChargesTypeId
                    //                                   //where pem.ProjectId == projectId && pem.Id == detailTableId
                    //                               where pem.Id == detailTableId
                    //                               select new ProjectFleetDetailViewModel
                    //                               {
                    //                                   Id = pem.Id,
                    //                                   ProjectId = pem.ProjectId,
                    //                                   VendorId = pem.VendorId,
                    //                                   //ItemCodeId = pem.ItemCodeId,
                    //                                   //ItemDescription = itm.ItemDescription,
                    //                                   ExtraMarkupPercentage = pem.ExtraMarkupPercentage,
                    //                                   //AdditionalMarkup = additionalMarkUp,
                    //                                   AdditionalMarkupPercentage = pem.AdditionalMarkupPercentage,
                    //                                   Qty = pem.Qty,
                    //                                   UOMForCustomerAndVendorId = pem.UOMForCustomerAndVendorId,
                    //                                   //RateTypeId = pem.RateTypeId,
                    //                                   // RateTypeName = rt.ChargesTypeName,
                    //                                   RawUnitCost = pem.RawUnitCost,
                    //                                   TotalCost = pem.TotalCost,
                    //                                   UnitPrice = pem.UnitPrice,
                    //                                   TotalPrice = pem.TotalPrice,
                    //                                   AssignAssetId = pem.AssignAssetId,
                    //                                   RefId = pem.RefId
                    //                               }).FirstOrDefault();
                    projectFleetDetailViewModel = (from pem in db.ProjectFleetDetail
                                                   join itm in db.ItemCode on pem.ItemCodeId equals itm.ItemCodeId
                                                   join uomcv in db.UOMforCustomerAndVendor on pem.UOMForCustomerAndVendorId equals uomcv.Id
                                                   where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                   //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                   //where pem.ProjectId == projectId && pem.Id == detailTableId
                                                   join uomcst in db.UOMforCustomerAndVendor on pem.CustomerUOMId equals uomcst.Id into cc
                                                   from uomcst in cc.DefaultIfEmpty()
                                                   join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                   from uomt in ff.DefaultIfEmpty()
                                                   join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                   from cstuomt in cst.DefaultIfEmpty()
                                                   where pem.Id == detailTableId
                                                   select new ProjectFleetDetailViewModel
                                                   {
                                                       Id = pem.Id,
                                                       ProjectId = pem.ProjectId,
                                                       VendorId = pem.VendorId,
                                                       ItemCodeId = pem.ItemCodeId,
                                                       ItemDescription = itm.ItemDescription,
                                                       //AdditionalMarkup = additionalMarkUp,
                                                       AdditionalMarkupPercentage = pem.AdditionalMarkupPercentage,
                                                       Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.Qty : 0,
                                                       UOMForCustomerAndVendorId = pem.UOMForCustomerAndVendorId,
                                                       RateTypeName = uomcv.UnitOfMeasureName,
                                                       RawUnitCost = pem.RawUnitCost,
                                                       TotalCost = pem.TotalCost,
                                                       ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.ExtraMarkupPercentage : 0,
                                                       UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.UnitPrice : 0,
                                                       TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TotalPrice : 0,
                                                       CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.CustomerUOMId : null,
                                                       AdditionalCost = pem.AdditionalCost,
                                                       VendorQty = pem.VendorQty,
                                                       IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.IsTaxApply : false,
                                                       TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TaxAmount : 0,
                                                       SubTotal = pem.SubTotal,
                                                       UOMType = cstuomt.MeasureTypeName,
                                                       VendorUOMType = uomt.MeasureTypeName
                                                   }).FirstOrDefault();
                    //projectFleetDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                    //                                              join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    //                                              join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                    //                                              join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                    //                                              where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                    //                                              pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                              && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectFleetDetailViewModel.VendorId
                    //                                              && jtc.Name == "Fleet"
                    //                                              orderby ic.ItemDescription
                    //                                              select new SelectListItem()
                    //                                              {
                    //                                                  Text = ic.ItemDescription,
                    //                                                  Value = ic.ItemCodeId.ToString(),
                    //                                              }).Distinct().ToList();
                    projectFleetDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                  join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                  join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                  join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                  where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                  pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                  && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectFleetDetailViewModel.VendorId
                                                                  && jtc.Name.Trim() == "Fleet" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                  select new SelectListItem()
                                                                  {
                                                                      Text = ic.ItemDescription,
                                                                      Value = ic.ItemCodeId.ToString(),
                                                                  }).Distinct().ToList();
                    projectFleetDetailViewModel.ListOfRateType = GetVendorUnits(projectFleetDetailViewModel.VendorId);
                    var res = GetCustomerUOM(project.CustomerId, projectFleetDetailViewModel.ItemCodeId);
                    projectFleetDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    projectFleetDetailViewModel = new ProjectFleetDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    projectFleetDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + projectFleetDetailViewModel.ExtraMarkupPercentage;
                    //projectFleetDetailViewModel.AdditionalMarkup = additionalMarkUp;
                    projectFleetDetailViewModel.RefId = Guid.NewGuid();
                }
                #region Common Code for AddEdit Mode
                projectFleetDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                            where vm.Status == (int)StatusEnum.Active
                                                             && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                            orderby vm.VendorName
                                                            select new SelectListItem()
                                                            {
                                                                Text = vm.VendorName,
                                                                Value = vm.Id.ToString(),
                                                            }).ToList();
                //projectFleetDetailViewModel.ListOfRateType = GetCustomerUnits(project.CustomerId);
                //projectFleetDetailViewModel.ListOfCustomerUOM = GetCustomerUnits(project.CustomerId);
                projectFleetDetailViewModel.IsRateFromMarkup = project.IsRateFromMarkup;
                //projectFleetDetailViewModel.ListOfAsset = (from ast in db.AssignAsset
                //                                           join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //                                           join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                //                                           from po in bb.DefaultIfEmpty()
                //                                           join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                //                                           from ac in aa.DefaultIfEmpty()
                //                                           where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                //                                           && ast.AssetEventAndStatusId == 0
                //                                           && ast.IsDeleted == false
                //                                           && ic.Status == (int)StatusEnum.Active
                //                                           && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                           select new SelectListItem()
                //                                           {
                //                                               Text = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                //                                               Value = ast.Id.ToString()
                //                                           }).ToList();
                #region New code changes Comments
                //CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                //if (customerPriceSheet != null)
                //{
                //    projectFleetDetailViewModel.ListOfItemCode = (from cpd in db.CustomerPriceSheetDetail
                //                                                  join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                //                                                  where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                //                                                  join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                //                                                  where psm.Status == (int)StatusEnum.Active
                //                                                  join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                //                                                  where jtc.Status == (int)StatusEnum.Active && jtc.Name.Trim() == "Fleet"
                //                                                  && cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                  && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                //                                                  orderby ic.ItemDescription
                //                                                  select new SelectListItem()
                //                                                  {
                //                                                      Text = ic.ItemDescription,
                //                                                      Value = ic.ItemCodeId.ToString(),
                //                                                  }).Distinct().ToList();
                //}
                //else
                //{
                //    projectFleetDetailViewModel.ListOfItemCode = new List<SelectListItem>();
                //} 
                #endregion
                #endregion
                projectFleetDetailViewModel.TaxApplicable = project.TaxApplicable;
                response.Data = projectFleetDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddEditFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditFleet failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditEquipment(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //string additionalMarkUp = "";
                decimal totalMarkupPer = 0;
                ProjectEquipmentDetailViewModel projectEquipmentDetailViewModel;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templateProjectId != Guid.Empty)
                    {
                        Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
                        if (project.CustomerId == templateProject.CustomerId)
                        {
                            isSameCustomer = true;
                            if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    projectEquipmentDetailViewModel = new ProjectEquipmentDetailViewModel();
                    projectEquipmentDetailViewModel = (from pem in db.ProjectEquipmentDetail
                                                       join itm in db.ItemCode on pem.ItemCodeId equals itm.ItemCodeId
                                                       join uomcv in db.UOMforCustomerAndVendor on pem.UOMForCustomerAndVendorId equals uomcv.Id
                                                       where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                       //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                       //where pem.ProjectId == projectId && pem.Id == detailTableId
                                                       join uomcst in db.UOMforCustomerAndVendor on pem.CustomerUOMId equals uomcst.Id into cc
                                                       from uomcst in cc.DefaultIfEmpty()
                                                       join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                       from uomt in ff.DefaultIfEmpty()
                                                       join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                       from cstuomt in cst.DefaultIfEmpty()
                                                       where pem.Id == detailTableId
                                                       select new ProjectEquipmentDetailViewModel
                                                       {
                                                           Id = pem.Id,
                                                           ProjectId = pem.ProjectId,
                                                           VendorId = pem.VendorId,
                                                           ItemCodeId = pem.ItemCodeId,
                                                           ItemDescription = itm.ItemDescription,
                                                           //AdditionalMarkup = additionalMarkUp,
                                                           AdditionalMarkupPercentage = pem.AdditionalMarkupPercentage,
                                                           Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.Qty : 0,
                                                           UOMForCustomerAndVendorId = pem.UOMForCustomerAndVendorId,
                                                           RateTypeName = uomcv.UnitOfMeasureName,
                                                           RawUnitCost = pem.RawUnitCost,
                                                           TotalCost = pem.TotalCost,
                                                           ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.ExtraMarkupPercentage : 0,
                                                           UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.UnitPrice : 0,
                                                           TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TotalPrice : 0,
                                                           CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.CustomerUOMId : null,
                                                           VendorQty = pem.VendorQty,
                                                           AdditionalCost = pem.AdditionalCost,
                                                           IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.IsTaxApply : false,
                                                           TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TaxAmount : 0,
                                                           SubTotal = pem.SubTotal,
                                                           UOMType = cstuomt.MeasureTypeName,
                                                           VendorUOMType = uomt.MeasureTypeName
                                                       }).FirstOrDefault();
                    //projectEquipmentDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                    //                                                  join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    //                                                  join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                    //                                                  join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                    //                                                  where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                    //                                                  pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                  && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectEquipmentDetailViewModel.VendorId
                    //                                                  && jtc.Name == "Equipment"
                    //                                                  orderby ic.ItemDescription
                    //                                                  select new SelectListItem()
                    //                                                  {
                    //                                                      Text = ic.ItemDescription,
                    //                                                      Value = ic.ItemCodeId.ToString(),
                    //                                                  }).Distinct().ToList();

                    projectEquipmentDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                      join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                      join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                      join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                      where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                      pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectEquipmentDetailViewModel.VendorId
                                                                      && jtc.Name.Trim() == "Equipment" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                      select new SelectListItem()
                                                                      {
                                                                          Text = ic.ItemDescription,
                                                                          Value = ic.ItemCodeId.ToString(),
                                                                      }).Distinct().ToList();
                    projectEquipmentDetailViewModel.ListOfRateType = GetVendorUnits(projectEquipmentDetailViewModel.VendorId);
                    var res = GetCustomerUOM(project.CustomerId, projectEquipmentDetailViewModel.ItemCodeId);
                    projectEquipmentDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    projectEquipmentDetailViewModel = new ProjectEquipmentDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    projectEquipmentDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + projectEquipmentDetailViewModel.ExtraMarkupPercentage;
                    //projectEquipmentDetailViewModel.AdditionalMarkup = additionalMarkUp;
                }
                #region Common Code for AddEdit Mode
                projectEquipmentDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                                where vm.Status == (int)StatusEnum.Active
                                                                 && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                orderby vm.VendorName
                                                                select new SelectListItem()
                                                                {
                                                                    Text = vm.VendorName,
                                                                    Value = vm.Id.ToString(),
                                                                }).ToList();
                //projectEquipmentDetailViewModel.ListOfRateType = GetCustomerUnits(project.CustomerId);
                //projectEquipmentDetailViewModel.ListOfCustomerUOM = GetCustomerUnits(project.CustomerId);
                projectEquipmentDetailViewModel.IsRateFromMarkup = project.IsRateFromMarkup;
                #region New Code Changes Commented
                //CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                //if (customerPriceSheet != null)
                //{
                //    projectEquipmentDetailViewModel.ListOfItemCode = (from cpd in db.CustomerPriceSheetDetail
                //                                                      join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                //                                                      where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                //                                                      join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                //                                                      where psm.Status == (int)StatusEnum.Active
                //                                                      join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                //                                                      where jtc.Status == (int)StatusEnum.Active && jtc.Name.Trim() == "Equipment"
                //                                                      && cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                      && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                //                                                      orderby ic.ItemDescription
                //                                                      select new SelectListItem()
                //                                                      {
                //                                                          Text = ic.ItemDescription,
                //                                                          Value = ic.ItemCodeId.ToString(),
                //                                                      }).Distinct().ToList();
                //}
                //else
                //{
                //    projectEquipmentDetailViewModel.ListOfItemCode = new List<SelectListItem>();
                //} 
                #endregion
                projectEquipmentDetailViewModel.TaxApplicable = project.TaxApplicable;
                #endregion

                response.Data = projectEquipmentDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddEditEquipment - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditEquipment failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditHaul(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //string additionalMarkUp = "";
                decimal totalMarkupPer = 0;
                ProjectHaulDetailViewModel projectHaulDetailViewModel;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/> <b>TotalMarkUp</b>={totalMarkupPer}";
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templateProjectId != Guid.Empty)
                    {
                        Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
                        if (project.CustomerId == templateProject.CustomerId)
                        {
                            isSameCustomer = true;
                            if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    projectHaulDetailViewModel = new ProjectHaulDetailViewModel();
                    projectHaulDetailViewModel = (from pem in db.ProjectHaulDetail
                                                  join itm in db.ItemCode on pem.ItemCodeId equals itm.ItemCodeId
                                                  join uomcv in db.UOMforCustomerAndVendor on pem.UOMForCustomerAndVendorId equals uomcv.Id
                                                  where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                  //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                  //where pem.ProjectId == projectId && pem.Id == detailTableId
                                                  join uomcst in db.UOMforCustomerAndVendor on pem.CustomerUOMId equals uomcst.Id into cc
                                                  from uomcst in cc.DefaultIfEmpty()
                                                  join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                  from uomt in ff.DefaultIfEmpty()
                                                  join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                  from cstuomt in cst.DefaultIfEmpty()
                                                  where pem.Id == detailTableId
                                                  select new ProjectHaulDetailViewModel
                                                  {
                                                      Id = pem.Id,
                                                      ProjectId = pem.ProjectId,
                                                      VendorId = pem.VendorId,
                                                      ItemCodeId = pem.ItemCodeId,
                                                      ItemDescription = itm.ItemDescription,
                                                      //AdditionalMarkup = additionalMarkUp,
                                                      AdditionalMarkupPercentage = pem.AdditionalMarkupPercentage,
                                                      Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.Qty : 0,
                                                      UOMForCustomerAndVendorId = pem.UOMForCustomerAndVendorId,
                                                      RateTypeName = uomcv.UnitOfMeasureName,
                                                      RawUnitCost = pem.RawUnitCost,
                                                      TotalCost = pem.TotalCost,
                                                      ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.ExtraMarkupPercentage : 0,
                                                      UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.UnitPrice : 0,
                                                      TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TotalPrice : 0,
                                                      CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.CustomerUOMId : null,
                                                      VendorQty = pem.VendorQty,
                                                      AdditionalCost = pem.AdditionalCost,
                                                      IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.IsTaxApply : false,
                                                      TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TaxAmount : 0,
                                                      SubTotal = pem.SubTotal,
                                                      UOMType = cstuomt.MeasureTypeName,
                                                      VendorUOMType = uomt.MeasureTypeName
                                                  }).FirstOrDefault();
                    //projectHaulDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                    //                                             join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    //                                             join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                    //                                             join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                    //                                             where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                    //                                             pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                             && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectHaulDetailViewModel.VendorId
                    //                                             && jtc.Name == "Hauler"
                    //                                             orderby ic.ItemDescription
                    //                                             select new SelectListItem()
                    //                                             {
                    //                                                 Text = ic.ItemDescription,
                    //                                                 Value = ic.ItemCodeId.ToString(),
                    //                                             }).Distinct().ToList();

                    projectHaulDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                 join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                 join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                 join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                 where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                 pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                 && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectHaulDetailViewModel.VendorId
                                                                 && jtc.Name.Trim() == "Hauler" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                 select new SelectListItem()
                                                                 {
                                                                     Text = ic.ItemDescription,
                                                                     Value = ic.ItemCodeId.ToString(),
                                                                 }).Distinct().ToList();
                    projectHaulDetailViewModel.ListOfRateType = GetVendorUnits(projectHaulDetailViewModel.VendorId);
                    var res = GetCustomerUOM(project.CustomerId, projectHaulDetailViewModel.ItemCodeId);
                    projectHaulDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    projectHaulDetailViewModel = new ProjectHaulDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    projectHaulDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + projectHaulDetailViewModel.ExtraMarkupPercentage;
                    //projectHaulDetailViewModel.AdditionalMarkup = additionalMarkUp;
                }
                #region Common Code for AddEdit Mode
                projectHaulDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                           where vm.Status == (int)StatusEnum.Active
                                                            && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           orderby vm.VendorName
                                                           select new SelectListItem()
                                                           {
                                                               Text = vm.VendorName,
                                                               Value = vm.Id.ToString(),
                                                           }).ToList();
                //projectHaulDetailViewModel.ListOfRateType = GetCustomerUnits(project.CustomerId);
                //projectHaulDetailViewModel.ListOfCustomerUOM = GetCustomerUnits(project.CustomerId);
                projectHaulDetailViewModel.IsRateFromMarkup = project.IsRateFromMarkup;

                #region New Code Changes Commented
                //CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                //if (customerPriceSheet != null)
                //{
                //    projectHaulDetailViewModel.ListOfItemCode = (from cpd in db.CustomerPriceSheetDetail
                //                                                 join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                //                                                 where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                //                                                 join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                //                                                 where psm.Status == (int)StatusEnum.Active
                //                                                 join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                //                                                 where jtc.Status == (int)StatusEnum.Active && jtc.Name.Trim() == "Hauler"
                //                                                 && cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                 && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                //                                                 orderby ic.ItemDescription
                //                                                 select new SelectListItem()
                //                                                 {
                //                                                     Text = ic.ItemDescription,
                //                                                     Value = ic.ItemCodeId.ToString(),
                //                                                 }).Distinct().ToList();
                //}
                //else
                //{
                //    projectHaulDetailViewModel.ListOfItemCode = new List<SelectListItem>();
                //} 
                #endregion

                #endregion
                projectHaulDetailViewModel.TaxApplicable = project.TaxApplicable;
                response.Data = projectHaulDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddEditHaul - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditHaul failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditService(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //string additionalMarkUp = "";
                decimal totalMarkupPer = 0;
                ProjectServiceDetailViewModel projectServiceDetailViewModel;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templateProjectId != Guid.Empty)
                    {
                        Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
                        if (project.CustomerId == templateProject.CustomerId)
                        {
                            isSameCustomer = true;
                            if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    projectServiceDetailViewModel = new ProjectServiceDetailViewModel();
                    projectServiceDetailViewModel = (from pem in db.ProjectServiceDetail
                                                     join itm in db.ItemCode on pem.ItemCodeId equals itm.ItemCodeId
                                                     join uomcv in db.UOMforCustomerAndVendor on pem.UOMForCustomerAndVendorId equals uomcv.Id
                                                     where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                     //where pem.ProjectId == projectId && pem.Id == detailTableId
                                                     join uomcst in db.UOMforCustomerAndVendor on pem.CustomerUOMId equals uomcst.Id into cc
                                                     from uomcst in cc.DefaultIfEmpty()
                                                     join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                     from uomt in ff.DefaultIfEmpty()
                                                     join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                     from cstuomt in cst.DefaultIfEmpty()
                                                     where pem.Id == detailTableId
                                                     select new ProjectServiceDetailViewModel
                                                     {
                                                         Id = pem.Id,
                                                         ProjectId = pem.ProjectId,
                                                         VendorId = pem.VendorId,
                                                         ItemCodeId = pem.ItemCodeId,
                                                         ItemDescription = itm.ItemDescription,
                                                         //AdditionalMarkup = additionalMarkUp,
                                                         AdditionalMarkupPercentage = pem.AdditionalMarkupPercentage,
                                                         Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.Qty : 0,
                                                         UOMForCustomerAndVendorId = pem.UOMForCustomerAndVendorId,
                                                         RateTypeName = uomcv.UnitOfMeasureName,
                                                         RawUnitCost = pem.RawUnitCost,
                                                         TotalCost = pem.TotalCost,
                                                         ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.ExtraMarkupPercentage : 0,
                                                         UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.UnitPrice : 0,
                                                         TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TotalPrice : 0,
                                                         CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.CustomerUOMId : null,
                                                         VendorQty = pem.VendorQty,
                                                         AdditionalCost = pem.AdditionalCost,
                                                         IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.IsTaxApply : false,
                                                         TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TaxAmount : 0,
                                                         SubTotal = pem.SubTotal,
                                                         UOMType = cstuomt.MeasureTypeName,
                                                         VendorUOMType = uomt.MeasureTypeName
                                                     }).FirstOrDefault();
                    //projectServiceDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                    //                                                join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    //                                                join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                    //                                                join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                    //                                                where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                    //                                                pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectServiceDetailViewModel.VendorId
                    //                                                && jtc.Name == "Service"
                    //                                                orderby ic.ItemDescription
                    //                                                select new SelectListItem()
                    //                                                {
                    //                                                    Text = ic.ItemDescription,
                    //                                                    Value = ic.ItemCodeId.ToString(),
                    //                                                }).Distinct().ToList();
                    projectServiceDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                    join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                    join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                    join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                    where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                    pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                    && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectServiceDetailViewModel.VendorId
                                                                    && jtc.Name.Trim() == "Service" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                    select new SelectListItem()
                                                                    {
                                                                        Text = ic.ItemDescription,
                                                                        Value = ic.ItemCodeId.ToString(),
                                                                    }).Distinct().ToList();
                    projectServiceDetailViewModel.ListOfRateType = GetVendorUnits(projectServiceDetailViewModel.VendorId);
                    var res = GetCustomerUOM(project.CustomerId, projectServiceDetailViewModel.ItemCodeId);
                    projectServiceDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    projectServiceDetailViewModel = new ProjectServiceDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    projectServiceDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + projectServiceDetailViewModel.ExtraMarkupPercentage;
                    //projectServiceDetailViewModel.AdditionalMarkup = additionalMarkUp;
                }
                #region Common Code for AddEdit Mode
                projectServiceDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                              where vm.Status == (int)StatusEnum.Active
                                                               && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              orderby vm.VendorName
                                                              select new SelectListItem()
                                                              {
                                                                  Text = vm.VendorName,
                                                                  Value = vm.Id.ToString(),
                                                              }).ToList();
                //projectServiceDetailViewModel.ListOfRateType = GetCustomerUnits(project.CustomerId);
                //projectServiceDetailViewModel.ListOfCustomerUOM = GetCustomerUnits(project.CustomerId);
                projectServiceDetailViewModel.IsRateFromMarkup = project.IsRateFromMarkup;

                #region New Code Changes Commented
                //CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                //if (customerPriceSheet != null)
                //{
                //    projectServiceDetailViewModel.ListOfItemCode = (from cpd in db.CustomerPriceSheetDetail
                //                                                    join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                //                                                    where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                //                                                    join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                //                                                    where psm.Status == (int)StatusEnum.Active
                //                                                    join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                //                                                    where jtc.Status == (int)StatusEnum.Active && jtc.Name.Trim() == "Service"
                //                                                    && cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                    && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                //                                                    orderby ic.ItemDescription
                //                                                    select new SelectListItem()
                //                                                    {
                //                                                        Text = ic.ItemDescription,
                //                                                        Value = ic.ItemCodeId.ToString(),
                //                                                    }).Distinct().ToList();
                //}
                //else
                //{
                //    projectServiceDetailViewModel.ListOfItemCode = new List<SelectListItem>();
                //} 
                #endregion
                #endregion
                projectServiceDetailViewModel.TaxApplicable = project.TaxApplicable;
                response.Data = projectServiceDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddEditService - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditService failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditMaterial(Guid projectId, Guid detailTableId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //string additionalMarkUp = "";
                decimal totalMarkupPer = 0;
                ProjectMaterialDetailViewModel projectMaterialDetailViewModel;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templateProjectId != Guid.Empty)
                    {
                        Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
                        if (project.CustomerId == templateProject.CustomerId)
                        {
                            isSameCustomer = true;
                            if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }

                    projectMaterialDetailViewModel = new ProjectMaterialDetailViewModel();
                    projectMaterialDetailViewModel = (from pem in db.ProjectMaterialDetail
                                                      join itm in db.ItemCode on pem.ItemCodeId equals itm.ItemCodeId
                                                      join uomcv in db.UOMforCustomerAndVendor on pem.UOMForCustomerAndVendorId equals uomcv.Id
                                                      where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                      //where pem.ProjectId == projectId && pem.Id == detailTableId
                                                      join uomcst in db.UOMforCustomerAndVendor on pem.CustomerUOMId equals uomcst.Id into cc
                                                      from uomcst in cc.DefaultIfEmpty()
                                                      join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                      from uomt in ff.DefaultIfEmpty()
                                                      join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                      from cstuomt in cst.DefaultIfEmpty()
                                                      where pem.Id == detailTableId
                                                      select new ProjectMaterialDetailViewModel
                                                      {
                                                          Id = pem.Id,
                                                          ProjectId = pem.ProjectId,
                                                          VendorId = pem.VendorId,
                                                          ItemCodeId = pem.ItemCodeId,
                                                          ItemDescription = itm.ItemDescription,
                                                          //AdditionalMarkup = additionalMarkUp,
                                                          AdditionalMarkupPercentage = pem.AdditionalMarkupPercentage,
                                                          Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.Qty : 0,
                                                          UOMForCustomerAndVendorId = pem.UOMForCustomerAndVendorId,
                                                          RateTypeName = uomcv.UnitOfMeasureName,
                                                          RawUnitCost = pem.RawUnitCost,
                                                          TotalCost = pem.TotalCost,
                                                          ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.ExtraMarkupPercentage : 0,
                                                          UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.UnitPrice : 0,
                                                          TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TotalPrice : 0,
                                                          CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.CustomerUOMId : null,
                                                          AdditionalCost = pem.AdditionalCost,
                                                          VendorQty = pem.VendorQty,
                                                          IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.IsTaxApply : false,
                                                          TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TaxAmount : 0,
                                                          SubTotal = pem.SubTotal,
                                                          UOMType = cstuomt.MeasureTypeName,
                                                          VendorUOMType = uomt.MeasureTypeName
                                                      }).FirstOrDefault();
                    //projectMaterialDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                    //                                                 join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                    //                                                 join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                    //                                                 join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                    //                                                 where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                    //                                                 pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                                 && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectMaterialDetailViewModel.VendorId
                    //                                                 && jtc.Name == "Material"
                    //                                                 orderby ic.ItemDescription
                    //                                                 select new SelectListItem()
                    //                                                 {
                    //                                                     Text = ic.ItemDescription,
                    //                                                     Value = ic.ItemCodeId.ToString(),
                    //                                                 }).Distinct().ToList();
                    projectMaterialDetailViewModel.ListOfItemCode = (from ic in db.ItemCode
                                                                     join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                                     join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                                     join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                                     where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                     pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                     && ic.Status == (int)StatusEnum.Active && pci.VendorId == projectMaterialDetailViewModel.VendorId
                                                                     && jtc.Name.Trim() == "Material" && jtc.Status == (int)StatusEnum.Active && psm.Status == (int)StatusEnum.Active
                                                                     select new SelectListItem()
                                                                     {
                                                                         Text = ic.ItemDescription,
                                                                         Value = ic.ItemCodeId.ToString(),
                                                                     }).Distinct().ToList();
                    projectMaterialDetailViewModel.ListOfRateType = GetVendorUnits(projectMaterialDetailViewModel.VendorId);
                    var res = GetCustomerUOM(project.CustomerId, projectMaterialDetailViewModel.ItemCodeId);
                    projectMaterialDetailViewModel.ListOfCustomerUOM = res.Data;
                }
                else  //Add Mode
                {
                    projectMaterialDetailViewModel = new ProjectMaterialDetailViewModel
                    {
                        Qty = 0,
                        RawUnitCost = 0,
                        TotalCost = 0,
                        UnitPrice = 0,
                        TotalPrice = 0,
                        ExtraMarkupPercentage = 0
                    };
                    projectMaterialDetailViewModel.AdditionalMarkupPercentage = totalMarkupPer + projectMaterialDetailViewModel.ExtraMarkupPercentage;
                    //projectMaterialDetailViewModel.AdditionalMarkup = additionalMarkUp;
                }
                #region Common Code for AddEdit Mode
                projectMaterialDetailViewModel.ListOfVendor = (from vm in db.VendorMaster
                                                               where vm.Status == (int)StatusEnum.Active
                                                                && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                               orderby vm.VendorName
                                                               select new SelectListItem()
                                                               {
                                                                   Text = vm.VendorName,
                                                                   Value = vm.Id.ToString(),
                                                               }).ToList();
                // projectMaterialDetailViewModel.ListOfRateType = GetCustomerUnits(project.CustomerId);
                //projectMaterialDetailViewModel.ListOfCustomerUOM = GetCustomerUnits(project.CustomerId);
                projectMaterialDetailViewModel.IsRateFromMarkup = project.IsRateFromMarkup;

                #region New Code Changes Commented
                //CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                //if (customerPriceSheet != null)
                //{
                //    projectMaterialDetailViewModel.ListOfItemCode = (from cpd in db.CustomerPriceSheetDetail
                //                                                     join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                //                                                     where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.Status == (int)StatusEnum.Active
                //                                                     join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                //                                                     where psm.Status == (int)StatusEnum.Active
                //                                                     join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                //                                                     where jtc.Status == (int)StatusEnum.Active && jtc.Name.Trim() == "Material"
                //                                                     && cpd.IsDeleted == false && cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                                     && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                //                                                     orderby ic.ItemDescription
                //                                                     select new SelectListItem()
                //                                                     {
                //                                                         Text = ic.ItemDescription,
                //                                                         Value = ic.ItemCodeId.ToString(),
                //                                                     }).Distinct().ToList();
                //}
                //else
                //{
                //    projectMaterialDetailViewModel.ListOfItemCode = new List<SelectListItem>();
                //} 
                #endregion
                #endregion
                projectMaterialDetailViewModel.TaxApplicable = project.TaxApplicable;
                response.Data = projectMaterialDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddEditMaterial - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddEditMaterial failed.";
            }
            return response;
        }

        public ApiResponseModel AddEditAsset(Guid projectId, Guid detailTableId, string TabType, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProjectAssetDetailViewModel projectAssetDetailViewModel;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                List<int> AssetEventAndStatusIds = new List<int> { 0, 2, 4, 7, 9, 12 }; //for Status=Available (0-Available,CheckIn-2,Found-4,Undo Broken-7,Undo Dispose-9,Lease Return-12) 
                if (detailTableId != Guid.Empty)  //Edit Mode
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templateProjectId != Guid.Empty)
                    {
                        Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
                        if (project.CustomerId == templateProject.CustomerId)
                        {
                            isSameCustomer = true;
                            if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }
                    projectAssetDetailViewModel = new ProjectAssetDetailViewModel();
                    projectAssetDetailViewModel = (from pem in db.ProjectAssetDetail
                                                   join ast in db.AssignAsset on pem.AssignAssetId equals ast.Id
                                                   where AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId) && ast.IsDeleted == false
                                                   join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                   from po in bb.DefaultIfEmpty()
                                                   join itm in db.ItemCode on ast.ItemCodeId equals itm.ItemCodeId
                                                   join c in db.UOMforCustomerAndVendor on pem.CustomerUOMId equals c.Id into cc
                                                   from uomcv in cc.DefaultIfEmpty()
                                                   where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                   //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId into dd
                                                   //from uom in dd.DefaultIfEmpty()
                                                   //where pem.Id == detailTableId && pem.ProjectId == projectId
                                                   join cstuomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                   from cstuomt in cst.DefaultIfEmpty()
                                                   where pem.Id == detailTableId
                                                   select new ProjectAssetDetailViewModel
                                                   {
                                                       Id = pem.Id,
                                                       ProjectId = pem.ProjectId,
                                                       ProjectBidItemDetailId = pem.ProjectBidItemDetailId,
                                                       TabType = TabType,
                                                       AssignAssetId = pem.AssignAssetId,
                                                       AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + itm.ItemDescription : ast.AssignAssetNo + '-' + itm.ItemDescription,
                                                       Qty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.Qty : 0,
                                                       RawUnitCost = pem.RawUnitCost,
                                                       TotalCost = pem.TotalCost,
                                                       ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.ExtraMarkUpPercentage : 0,
                                                       UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.UnitPrice : 0,
                                                       TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TotalPrice : 0,
                                                       CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.CustomerUOMId : null,
                                                       CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcv.UnitOfMeasureName : "",
                                                       IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.IsTaxApply : false,
                                                       AdditionalCost = pem.AdditionalCost,
                                                       TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? pem.TaxAmount : 0,
                                                       VendorQty = pem.VendorQty,
                                                       SubTotal = pem.SubTotal,
                                                       AssetUOMType = cstuomt.MeasureTypeName
                                                   }).FirstOrDefault();

                    Guid itemcodeId = db.AssignAsset.Where(p => p.Id == projectAssetDetailViewModel.AssignAssetId && p.IsDeleted == false).Select(p => p.ItemCodeId).FirstOrDefault();
                    var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == project.CustomerId).CustomerPriceSheetId;
                    projectAssetDetailViewModel.ListOfCustomerUOM = (from cpd in db.CustomerPriceSheetDetail
                                                                     join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                                                     from uom in aa.DefaultIfEmpty()
                                                                     where uom.Status == (int)StatusEnum.Active
                                                                         && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                                         //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         && cpd.CustomerPriceSheetId == customerPriceSheetid
                                                                          && cpd.IsDeleted == false && cpd.ItemCodeId == itemcodeId
                                                                     select new SelectListItem()
                                                                     {
                                                                         Text = uom.UnitOfMeasureName,
                                                                         Value = uom.Id.ToString(),
                                                                     }).ToList();
                }
                else  //Add Mode
                {
                    projectAssetDetailViewModel = new ProjectAssetDetailViewModel();
                }
                #region Common Code for AddEdit Mode
                //projectAssetDetailViewModel.ListOfCustomerUOM = GetCustomerUnits(project.CustomerId);
                projectAssetDetailViewModel.IsRateFromMarkup = project.IsRateFromMarkup;

                projectAssetDetailViewModel.ListOfAsset = (from ast in db.AssignAsset
                                                           join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                           where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                           join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                           from po in bb.DefaultIfEmpty()
                                                           join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                           from ac in aa.DefaultIfEmpty()
                                                           where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == TabType
                                                           && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                           && ast.IsDeleted == false
                                                           select new SelectListItem()
                                                           {
                                                               Text = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                               Value = ast.Id.ToString()
                                                           }).ToList();
                #endregion
                projectAssetDetailViewModel.TaxApplicable = project.TaxApplicable;
                response.Data = projectAssetDetailViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddEditAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Add/Edit Asset failed.";
            }
            return response;
        }

        public ApiResponseModel SaveProjectJobItems(ProjectJobItemsViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    if (request.ProjectId == Guid.Empty)
                    {
                        response.Message = CommonString.NoRecordFound;
                        response.Code = (int)HttpStatusCode.NotFound;
                        return response;
                    }
                    #region Is Duplicate record checking
                    bool IsDuplicate = false;
                    if (request.Id != Guid.Empty)
                        IsDuplicate = db.ProjectBidItemDetail.Any(p => p.ProjectId == request.ProjectId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId && p.Id != request.Id);
                    else
                        IsDuplicate = db.ProjectBidItemDetail.Any(p => p.ProjectId == request.ProjectId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId);
                    if (IsDuplicate)
                    {
                        response.Code = (int)HttpStatusCode.AlreadyReported;
                        response.Message = "This Bid Class and Bid Item already exists!";
                        return response;
                    }
                    #endregion

                    #region Remove Old Detail Table Data
                    //List<ProjectEmployeeDetail> oldProjectEmployeeDetail = (from ed in db.ProjectEmployeeDetail
                    //                                                        join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                    //                                                        where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                    //                                                        && bid.BidItemId == request.BidItemId
                    //                                                        select ed).ToList();
                    //if (oldProjectEmployeeDetail != null && oldProjectEmployeeDetail.Count > 0)
                    //{
                    //    db.ProjectEmployeeDetail.RemoveRange(oldProjectEmployeeDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}

                    //List<ProjectFleetDetail> oldProjectFleetDetail = (from ed in db.ProjectFleetDetail
                    //                                                  join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                    //                                                  where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                    //                                                  && bid.BidItemId == request.BidItemId
                    //                                                  select ed).ToList();
                    //if (oldProjectFleetDetail != null && oldProjectFleetDetail.Count > 0)
                    //{
                    //    db.ProjectFleetDetail.RemoveRange(oldProjectFleetDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}
                    //List<ProjectEquipmentDetail> oldProjectEquipmentDetail = (from ed in db.ProjectEquipmentDetail
                    //                                                          join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                    //                                                          where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                    //                                                          && bid.BidItemId == request.BidItemId
                    //                                                          select ed).ToList();
                    //if (oldProjectEquipmentDetail != null && oldProjectEquipmentDetail.Count > 0)
                    //{
                    //    db.ProjectEquipmentDetail.RemoveRange(oldProjectEquipmentDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}
                    //List<ProjectHaulDetail> oldProjectHaulDetail = (from ed in db.ProjectHaulDetail
                    //                                                join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                    //                                                where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                    //                                                && bid.BidItemId == request.BidItemId
                    //                                                select ed).ToList();
                    //if (oldProjectHaulDetail != null && oldProjectHaulDetail.Count > 0)
                    //{
                    //    db.ProjectHaulDetail.RemoveRange(oldProjectHaulDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}
                    //List<ProjectServiceDetail> oldProjectServiceDetail = (from ed in db.ProjectServiceDetail
                    //                                                      join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                    //                                                      where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                    //                                                      && bid.BidItemId == request.BidItemId
                    //                                                      select ed).ToList();
                    //if (oldProjectServiceDetail != null && oldProjectServiceDetail.Count > 0)
                    //{
                    //    db.ProjectServiceDetail.RemoveRange(oldProjectServiceDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}
                    //List<ProjectMaterialDetail> oldProjectMaterialDetail = (from ed in db.ProjectMaterialDetail
                    //                                                        join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                    //                                                        where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                    //                                                        && bid.BidItemId == request.BidItemId
                    //                                                        select ed).ToList();
                    //if (oldProjectMaterialDetail != null && oldProjectMaterialDetail.Count > 0)
                    //{
                    //    db.ProjectMaterialDetail.RemoveRange(oldProjectMaterialDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}

                    //List<ProjectAssetDetail> oldProjectFleetAssetDetail = (from ed in db.ProjectAssetDetail
                    //                                                       join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                    //                                                       where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                    //                                                       && bid.BidItemId == request.BidItemId && ed.TabType == "Fleet"
                    //                                                       select ed).ToList();
                    //if (oldProjectFleetAssetDetail != null && oldProjectFleetAssetDetail.Count > 0)
                    //{
                    //    db.ProjectAssetDetail.RemoveRange(oldProjectFleetAssetDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}

                    //List<ProjectAssetDetail> oldProjectEquipmentAssetDetail = (from ed in db.ProjectAssetDetail
                    //                                                           join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                    //                                                           where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                    //                                                           && bid.BidItemId == request.BidItemId && ed.TabType == "Equipment"
                    //                                                           select ed).ToList();
                    //if (oldProjectEquipmentAssetDetail != null && oldProjectEquipmentAssetDetail.Count > 0)
                    //{
                    //    db.ProjectAssetDetail.RemoveRange(oldProjectEquipmentAssetDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}

                    List<ProjectAssetDetail> oldProjectHaulAssetDetail = (from ed in db.ProjectAssetDetail
                                                                          join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                                                                          where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                                                                          && bid.BidItemId == request.BidItemId && ed.TabType == "Haul"
                                                                          select ed).ToList();
                    if (oldProjectHaulAssetDetail != null && oldProjectHaulAssetDetail.Count > 0)
                    {
                        db.ProjectAssetDetail.RemoveRange(oldProjectHaulAssetDetail);
                        db.SaveChanges();//Do Not Remove This
                    }

                    List<ProjectAssetDetail> oldProjectServiceAssetDetail = (from ed in db.ProjectAssetDetail
                                                                             join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                                                                             where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                                                                             && bid.BidItemId == request.BidItemId && ed.TabType == "Service"
                                                                             select ed).ToList();
                    if (oldProjectServiceAssetDetail != null && oldProjectServiceAssetDetail.Count > 0)
                    {
                        db.ProjectAssetDetail.RemoveRange(oldProjectServiceAssetDetail);
                        db.SaveChanges();//Do Not Remove This
                    }


                    List<ProjectAssetDetail> oldProjectMaterialAssetDetail = (from ed in db.ProjectAssetDetail
                                                                              join bid in db.ProjectBidItemDetail on ed.ProjectBidItemDetailId equals bid.Id
                                                                              where ed.ProjectId == request.ProjectId && bid.BidClassId == request.BidClassId
                                                                              && bid.BidItemId == request.BidItemId && ed.TabType == "Material"
                                                                              select ed).ToList();
                    if (oldProjectMaterialAssetDetail != null && oldProjectMaterialAssetDetail.Count > 0)
                    {
                        db.ProjectAssetDetail.RemoveRange(oldProjectMaterialAssetDetail);
                        db.SaveChanges();//Do Not Remove This
                    }

                    #region Remove Old ProjectBidItemDetail
                    //List<ProjectBidItemDetail> oldProjectBidItemDetail = db.ProjectBidItemDetail.Where(p => p.ProjectId == request.ProjectId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId).ToList();
                    //if (oldProjectBidItemDetail != null && oldProjectBidItemDetail.Count > 0)
                    //{
                    //    db.ProjectBidItemDetail.RemoveRange(oldProjectBidItemDetail);
                    //    db.SaveChanges();//Do Not Remove This
                    //}
                    #endregion

                    #endregion

                    #region Insert In Detail Table

                    #region Old Code Need TO Delete --> Delete This Code
                    //TODO: Delete This Commented Code 
                    //ProjectBidItemDetail projectTask = new ProjectBidItemDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    BidClassId = request.BidClassId,
                    //    BidItemId = request.BidItemId,
                    //    BidItemQty = request.BidItemQty,
                    //    NetProfitMargin = request.NetProfitMargin,
                    //    NetProfitMarkup = request.NetProfitMarkup,
                    //};
                    //db.ProjectBidItemDetail.Add(projectTask);
                    //db.SaveChanges();//Do Not Remove This 
                    #endregion

                    ProjectBidItemDetail projectTask;
                    bool isTaskEditMode = true;
                    projectTask = db.ProjectBidItemDetail.FirstOrDefault(p => p.ProjectId == request.ProjectId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId);
                    if (projectTask != null)
                    {
                        projectTask.BidClassId = request.BidClassId;
                        projectTask.BidItemId = request.BidItemId;
                        projectTask.BidItemQty = request.BidItemQty;
                        projectTask.NetProfitMargin = request.NetProfitMargin;
                        projectTask.NetProfitMarkup = request.NetProfitMarkup;
                    }
                    else
                    {
                        projectTask = new ProjectBidItemDetail
                        {
                            Id = Guid.NewGuid(),
                            ProjectId = request.ProjectId,
                            BidClassId = request.BidClassId,
                            BidItemId = request.BidItemId,
                            BidItemQty = request.BidItemQty,
                            NetProfitMargin = request.NetProfitMargin,
                            NetProfitMarkup = request.NetProfitMarkup,
                        };
                        db.ProjectBidItemDetail.Add(projectTask);
                        isTaskEditMode = false;
                    }
                    db.SaveChanges();//Do Not Remove This

                    #region Employee Tab

                    if (isTaskEditMode)
                    {
                        List<ProjectEmployeeDetail> oldEmployeeDetails = db.ProjectEmployeeDetail.Where(p => p.ProjectBidItemDetailId == projectTask.Id).ToList();
                        List<Guid> newEmployeeDetailsIds = request.ProjectEmployees.Select(p => p.Id).ToList();
                        List<ProjectEmployeeDetail> deleteEmployeeDetailList = oldEmployeeDetails.Where(p => !newEmployeeDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteEmployeeDetailList != null && deleteEmployeeDetailList.Count > 0)
                        {
                            db.ProjectEmployeeDetail.RemoveRange(deleteEmployeeDetailList);
                        }

                        List<Guid> oldEmployeeIds = oldEmployeeDetails.Select(p => p.Id).ToList();
                        List<ProjectEmployeeDetailViewModel> updatedEmployees = request.ProjectEmployees.Where(p => p.Id != Guid.Empty & oldEmployeeIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedEmployees)
                        {
                            var updateEmployee = db.ProjectEmployeeDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateEmployee != null)
                            {
                                updateEmployee.ProjectBidItemDetailId = projectTask.Id;
                                updateEmployee.EmployeeId = item.EmployeeId;
                                updateEmployee.EmployeeTitleId = item.EmployeeTitleId == Guid.Empty ? null : item.EmployeeTitleId;
                                updateEmployee.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updateEmployee.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updateEmployee.UOMForCustomerAndVendorId = item.UOMForCustomerAndVendorId;
                                updateEmployee.Hours = item.Hours;
                                updateEmployee.TotalCost = item.TotalCost;
                                updateEmployee.RawUnitCost = item.RawUnitCost;
                                updateEmployee.UnitPrice = item.UnitPrice;
                                updateEmployee.TotalPrice = item.TotalPrice;
                                updateEmployee.RefId = item.RefId;
                                updateEmployee.ItemCodeId = item.isPerDiemSetting == false ? item.ItemCodeId : null;
                                updateEmployee.PerDiemSettingId = item.isPerDiemSetting == true ? item.ItemCodeId : null;
                                updateEmployee.IsTaxApply = item.IsTaxApply;
                                updateEmployee.TaxAmount = item.TaxAmount;
                                updateEmployee.AdditionalCost = item.AdditionalCost;
                                updateEmployee.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ProjectEmployeeDetail> newEmployeeAdded = request.ProjectEmployees.Where(p => p.Id == Guid.Empty).Select(p => new ProjectEmployeeDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        EmployeeId = p.EmployeeId,
                        EmployeeTitleId = p.EmployeeTitleId == Guid.Empty ? null : p.EmployeeTitleId,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                        Hours = p.Hours,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        RefId = p.RefId,
                        ItemCodeId = p.isPerDiemSetting == false ? p.ItemCodeId : null,
                        PerDiemSettingId = p.isPerDiemSetting == true ? p.ItemCodeId : null,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        AdditionalCost = p.AdditionalCost,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newEmployeeAdded != null && newEmployeeAdded.Count > 0)
                    {
                        db.ProjectEmployeeDetail.AddRange(newEmployeeAdded);
                    }

                    #endregion

                    #region Fleet Tab

                    if (isTaskEditMode)
                    {
                        List<ProjectFleetDetail> oldFleetDetails = db.ProjectFleetDetail.Where(p => p.ProjectBidItemDetailId == projectTask.Id).ToList();
                        List<Guid> newFleetDetailsIds = request.ProjectFleets.Select(p => p.Id).ToList();
                        List<ProjectFleetDetail> deleteFleetDetailList = oldFleetDetails.Where(p => !newFleetDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteFleetDetailList != null && deleteFleetDetailList.Count > 0)
                        {
                            db.ProjectFleetDetail.RemoveRange(deleteFleetDetailList);
                        }

                        List<Guid> oldFleetIds = oldFleetDetails.Select(p => p.Id).ToList();
                        List<ProjectFleetDetailViewModel> updatedFleets = request.ProjectFleets.Where(p => p.Id != Guid.Empty & oldFleetIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedFleets)
                        {
                            var updateFleet = db.ProjectFleetDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateFleet != null)
                            {
                                updateFleet.ProjectBidItemDetailId = projectTask.Id;
                                updateFleet.VendorId = item.VendorId;
                                updateFleet.AssignAssetId = item.AssignAssetId;
                                updateFleet.UOMForCustomerAndVendorId = item.UOMForCustomerAndVendorId;
                                updateFleet.Qty = item.Qty;
                                updateFleet.TotalCost = item.TotalCost;
                                updateFleet.RawUnitCost = item.RawUnitCost;
                                updateFleet.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updateFleet.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updateFleet.UnitPrice = item.UnitPrice;
                                updateFleet.TotalPrice = item.TotalPrice;
                                updateFleet.RefId = item.RefId;
                                updateFleet.ItemCodeId = item.ItemCodeId;
                                updateFleet.CustomerUOMId = item.CustomerUOMId;
                                updateFleet.AdditionalCost = item.AdditionalCost;
                                updateFleet.VendorQty = item.VendorQty;
                                updateFleet.IsTaxApply = item.IsTaxApply;
                                updateFleet.TaxAmount = item.TaxAmount;
                                updateFleet.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ProjectFleetDetail> projectFleetDetails = request.ProjectFleets.Where(p => p.Id == Guid.Empty).Select(p => new ProjectFleetDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        VendorId = p.VendorId,
                        //ItemCodeId = p.ItemCodeId,
                        AssignAssetId = p.AssignAssetId,
                        UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        RefId = p.RefId,
                        ItemCodeId = p.ItemCodeId,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (projectFleetDetails != null && projectFleetDetails.Count > 0)
                    {
                        db.ProjectFleetDetail.AddRange(projectFleetDetails);
                    }

                    if (isTaskEditMode)
                    {
                        List<ProjectAssetDetail> oldFleetAssetDetails = db.ProjectAssetDetail.Where(p => p.ProjectBidItemDetailId == projectTask.Id && p.TabType == "Fleet").ToList();
                        List<Guid> newFleetAssetDetailsIds = request.ProjectFleetAssets.Select(p => p.Id).ToList();
                        List<ProjectAssetDetail> deleteFleetAseetDetailList = oldFleetAssetDetails.Where(p => !newFleetAssetDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteFleetAseetDetailList != null && deleteFleetAseetDetailList.Count > 0)
                        {
                            db.ProjectAssetDetail.RemoveRange(deleteFleetAseetDetailList);
                        }

                        List<Guid> oldFleetAssetIds = oldFleetAssetDetails.Select(p => p.Id).ToList();
                        List<ProjectAssetDetailViewModel> updatedFleetAssets = request.ProjectFleetAssets.Where(p => p.Id != Guid.Empty & oldFleetAssetIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedFleetAssets)
                        {
                            var updateFleetAsset = db.ProjectAssetDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateFleetAsset != null)
                            {
                                updateFleetAsset.ProjectBidItemDetailId = projectTask.Id;
                                updateFleetAsset.TabType = "Fleet";
                                updateFleetAsset.AssignAssetId = item.AssignAssetId;
                                updateFleetAsset.Qty = item.Qty;
                                updateFleetAsset.RawUnitCost = item.RawUnitCost;
                                updateFleetAsset.TotalCost = item.TotalCost;
                                updateFleetAsset.CustomerUOMId = item.CustomerUOMId;
                                updateFleetAsset.ExtraMarkUpPercentage = item.ExtraMarkUpPercentage;
                                updateFleetAsset.UnitPrice = item.UnitPrice;
                                updateFleetAsset.TotalPrice = item.TotalPrice;
                                updateFleetAsset.IsTaxApply = item.IsTaxApply;
                                updateFleetAsset.AdditionalCost = item.AdditionalCost;
                                updateFleetAsset.TaxAmount = item.TaxAmount;
                                updateFleetAsset.VendorQty = item.VendorQty;
                                updateFleetAsset.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ProjectAssetDetail> projectFleetAssetDetails = request.ProjectFleetAssets.Where(p => p.Id == Guid.Empty).Select(p => new ProjectAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        TabType = "Fleet",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (projectFleetAssetDetails != null && projectFleetAssetDetails.Count > 0)
                    {
                        db.ProjectAssetDetail.AddRange(projectFleetAssetDetails);
                    }

                    #endregion

                    #region Equipment Tab
                    if (isTaskEditMode)
                    {

                        List<ProjectEquipmentDetail> oldEquipmentsDetails = db.ProjectEquipmentDetail.Where(p => p.ProjectBidItemDetailId == projectTask.Id).ToList();
                        List<Guid> newEquipmentDetailsIds = request.ProjectEquipments.Select(p => p.Id).ToList();
                        List<ProjectEquipmentDetail> deleteEquipmentDetailList = oldEquipmentsDetails.Where(p => !newEquipmentDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteEquipmentDetailList != null && deleteEquipmentDetailList.Count > 0)
                        {
                            db.ProjectEquipmentDetail.RemoveRange(deleteEquipmentDetailList);
                        }

                        List<Guid> oldEquipmentIds = oldEquipmentsDetails.Select(p => p.Id).ToList();
                        List<ProjectEquipmentDetailViewModel> updatedEquipments = request.ProjectEquipments.Where(p => p.Id != Guid.Empty & oldEquipmentIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedEquipments)
                        {
                            var updateEquipment = db.ProjectEquipmentDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateEquipment != null)
                            {
                                updateEquipment.ProjectBidItemDetailId = projectTask.Id;
                                updateEquipment.VendorId = item.VendorId;
                                updateEquipment.ItemCodeId = item.ItemCodeId;
                                updateEquipment.UOMForCustomerAndVendorId = item.UOMForCustomerAndVendorId;
                                updateEquipment.Qty = item.Qty;
                                updateEquipment.TotalCost = item.TotalCost;
                                updateEquipment.RawUnitCost = item.RawUnitCost;
                                updateEquipment.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updateEquipment.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updateEquipment.UnitPrice = item.UnitPrice;
                                updateEquipment.TotalPrice = item.TotalPrice;
                                updateEquipment.CustomerUOMId = item.CustomerUOMId;
                                updateEquipment.AdditionalCost = item.AdditionalCost;
                                updateEquipment.VendorQty = item.VendorQty;
                                updateEquipment.IsTaxApply = item.IsTaxApply;
                                updateEquipment.TaxAmount = item.TaxAmount;
                                updateEquipment.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ProjectEquipmentDetail> newEquipmentAdded = request.ProjectEquipments.Where(p => p.Id == Guid.Empty).Select(p => new ProjectEquipmentDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        VendorId = p.VendorId,
                        ItemCodeId = p.ItemCodeId,
                        UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newEquipmentAdded != null && newEquipmentAdded.Count > 0)
                    {
                        db.ProjectEquipmentDetail.AddRange(newEquipmentAdded);
                    }

                    if (isTaskEditMode)
                    {
                        List<ProjectAssetDetail> oldEquipmentAssetDetails = db.ProjectAssetDetail.Where(p => p.ProjectBidItemDetailId == projectTask.Id && p.TabType == "Equipment").ToList();
                        List<Guid> newEquipmentAssetDetailsIds = request.ProjectEquipmentAssets.Select(p => p.Id).ToList();
                        List<ProjectAssetDetail> deleteEquipmentAseetDetailList = oldEquipmentAssetDetails.Where(p => !newEquipmentAssetDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteEquipmentAseetDetailList != null && deleteEquipmentAseetDetailList.Count > 0)
                        {
                            db.ProjectAssetDetail.RemoveRange(deleteEquipmentAseetDetailList);
                        }

                        List<Guid> oldEquipmentAssetIds = oldEquipmentAssetDetails.Select(p => p.Id).ToList();
                        List<ProjectAssetDetailViewModel> updateEquipmentAssets = request.ProjectEquipmentAssets.Where(p => p.Id != Guid.Empty & oldEquipmentAssetIds.Contains(p.Id)).ToList();
                        foreach (var item in updateEquipmentAssets)
                        {
                            var updateEquipmentAsset = db.ProjectAssetDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateEquipmentAsset != null)
                            {
                                updateEquipmentAsset.ProjectBidItemDetailId = projectTask.Id;
                                updateEquipmentAsset.TabType = "Equipment";
                                updateEquipmentAsset.AssignAssetId = item.AssignAssetId;
                                updateEquipmentAsset.Qty = item.Qty;
                                updateEquipmentAsset.RawUnitCost = item.RawUnitCost;
                                updateEquipmentAsset.TotalCost = item.TotalCost;
                                updateEquipmentAsset.CustomerUOMId = item.CustomerUOMId;
                                updateEquipmentAsset.ExtraMarkUpPercentage = item.ExtraMarkUpPercentage;
                                updateEquipmentAsset.UnitPrice = item.UnitPrice;
                                updateEquipmentAsset.TotalPrice = item.TotalPrice;
                                updateEquipmentAsset.IsTaxApply = item.IsTaxApply;
                                updateEquipmentAsset.AdditionalCost = item.AdditionalCost;
                                updateEquipmentAsset.TaxAmount = item.TaxAmount;
                                updateEquipmentAsset.VendorQty = item.VendorQty;
                                updateEquipmentAsset.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ProjectAssetDetail> newEquipmentAssetDetails = request.ProjectEquipmentAssets.Where(p => p.Id == Guid.Empty).Select(p => new ProjectAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        TabType = "Equipment",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newEquipmentAssetDetails != null && newEquipmentAssetDetails.Count > 0)
                    {
                        db.ProjectAssetDetail.AddRange(newEquipmentAssetDetails);
                    }

                    #endregion

                    #region Haul Tab
                    if (isTaskEditMode)
                    {
                        List<ProjectHaulDetail> oldHaulDetails = db.ProjectHaulDetail.Where(p => p.ProjectBidItemDetailId == projectTask.Id).ToList();
                        List<Guid> newHaulDetailsIds = request.ProjectHauls.Select(p => p.Id).ToList();
                        List<ProjectHaulDetail> deleteHaulDetailList = oldHaulDetails.Where(p => !newHaulDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteHaulDetailList != null && deleteHaulDetailList.Count > 0)
                        {
                            db.ProjectHaulDetail.RemoveRange(deleteHaulDetailList);
                        }

                        List<Guid> oldHaulIds = oldHaulDetails.Select(p => p.Id).ToList();
                        List<ProjectHaulDetailViewModel> updatedHauls = request.ProjectHauls.Where(p => p.Id != Guid.Empty & oldHaulIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedHauls)
                        {
                            var updatedHaul = db.ProjectHaulDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updatedHaul != null)
                            {
                                updatedHaul.ProjectBidItemDetailId = projectTask.Id;
                                updatedHaul.VendorId = item.VendorId;
                                updatedHaul.ItemCodeId = item.ItemCodeId;
                                updatedHaul.UOMForCustomerAndVendorId = item.UOMForCustomerAndVendorId;
                                updatedHaul.Qty = item.Qty;
                                updatedHaul.TotalCost = item.TotalCost;
                                updatedHaul.RawUnitCost = item.RawUnitCost;
                                updatedHaul.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updatedHaul.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updatedHaul.UnitPrice = item.UnitPrice;
                                updatedHaul.TotalPrice = item.TotalPrice;
                                updatedHaul.CustomerUOMId = item.CustomerUOMId;
                                updatedHaul.AdditionalCost = item.AdditionalCost;
                                updatedHaul.VendorQty = item.VendorQty;
                                updatedHaul.IsTaxApply = item.IsTaxApply;
                                updatedHaul.TaxAmount = item.TaxAmount;
                                updatedHaul.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ProjectHaulDetail> newHaulAdded = request.ProjectHauls.Where(p => p.Id == Guid.Empty).Select(p => new ProjectHaulDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        VendorId = p.VendorId,
                        ItemCodeId = p.ItemCodeId,
                        UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newHaulAdded != null && newHaulAdded.Count > 0)
                    {
                        db.ProjectHaulDetail.AddRange(newHaulAdded);
                    }

                    #endregion

                    #region Service Tab

                    if (isTaskEditMode)
                    {
                        List<ProjectServiceDetail> oldServiceDetails = db.ProjectServiceDetail.Where(p => p.ProjectBidItemDetailId == projectTask.Id).ToList();
                        List<Guid> newServiceDetailsIds = request.ProjectServices.Select(p => p.Id).ToList();
                        List<ProjectServiceDetail> deleteServiceDetailList = oldServiceDetails.Where(p => !newServiceDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteServiceDetailList != null && deleteServiceDetailList.Count > 0)
                        {
                            db.ProjectServiceDetail.RemoveRange(deleteServiceDetailList);
                        }

                        List<Guid> oldServiceIds = oldServiceDetails.Select(p => p.Id).ToList();
                        List<ProjectServiceDetailViewModel> updatedServices = request.ProjectServices.Where(p => p.Id != Guid.Empty & oldServiceIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedServices)
                        {
                            var updatedService = db.ProjectServiceDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updatedService != null)
                            {
                                updatedService.ProjectBidItemDetailId = projectTask.Id;
                                updatedService.VendorId = item.VendorId;
                                updatedService.ItemCodeId = item.ItemCodeId;
                                updatedService.UOMForCustomerAndVendorId = item.UOMForCustomerAndVendorId;
                                updatedService.Qty = item.Qty;
                                updatedService.TotalCost = item.TotalCost;
                                updatedService.RawUnitCost = item.RawUnitCost;
                                updatedService.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updatedService.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updatedService.UnitPrice = item.UnitPrice;
                                updatedService.TotalPrice = item.TotalPrice;
                                updatedService.CustomerUOMId = item.CustomerUOMId;
                                updatedService.AdditionalCost = item.AdditionalCost;
                                updatedService.VendorQty = item.VendorQty;
                                updatedService.IsTaxApply = item.IsTaxApply;
                                updatedService.TaxAmount = item.TaxAmount;
                                updatedService.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ProjectServiceDetail> newServiceAdd = request.ProjectServices.Where(p => p.Id == Guid.Empty).Select(p => new ProjectServiceDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        VendorId = p.VendorId,
                        ItemCodeId = p.ItemCodeId,
                        UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (newServiceAdd != null && newServiceAdd.Count > 0)
                    {
                        db.ProjectServiceDetail.AddRange(newServiceAdd);
                    }
                    #endregion

                    #region Material Tab

                    if (isTaskEditMode)
                    {

                        List<ProjectMaterialDetail> oldMaterialDetails = db.ProjectMaterialDetail.Where(p => p.ProjectBidItemDetailId == projectTask.Id).ToList();
                        List<Guid> newMaterialDetailsIds = request.ProjectMaterials.Select(p => p.Id).ToList();
                        List<ProjectMaterialDetail> deleteMaterialDetailList = oldMaterialDetails.Where(p => !newMaterialDetailsIds.Any(u => u == p.Id)).ToList();
                        if (deleteMaterialDetailList != null && deleteMaterialDetailList.Count > 0)
                        {
                            db.ProjectMaterialDetail.RemoveRange(deleteMaterialDetailList);
                        }

                        List<Guid> oldMaterialIds = deleteMaterialDetailList.Select(p => p.Id).ToList();
                        List<ProjectMaterialDetailViewModel> updatedMaterials = request.ProjectMaterials.Where(p => p.Id != Guid.Empty & oldMaterialIds.Contains(p.Id)).ToList();
                        foreach (var item in updatedMaterials)
                        {
                            var updateMaterial = db.ProjectMaterialDetail.FirstOrDefault(p => p.Id == item.Id);
                            if (updateMaterial != null)
                            {
                                updateMaterial.ProjectBidItemDetailId = projectTask.Id;
                                updateMaterial.VendorId = item.VendorId;
                                updateMaterial.ItemCodeId = item.ItemCodeId;
                                updateMaterial.UOMForCustomerAndVendorId = item.UOMForCustomerAndVendorId;
                                updateMaterial.Qty = item.Qty;
                                updateMaterial.TotalCost = item.TotalCost;
                                updateMaterial.RawUnitCost = item.RawUnitCost;
                                updateMaterial.ExtraMarkupPercentage = item.ExtraMarkupPercentage;
                                updateMaterial.AdditionalMarkupPercentage = item.AdditionalMarkupPercentage + item.ExtraMarkupPercentage;
                                updateMaterial.UnitPrice = item.UnitPrice;
                                updateMaterial.TotalPrice = item.TotalPrice;
                                updateMaterial.CustomerUOMId = item.CustomerUOMId;
                                updateMaterial.AdditionalCost = item.AdditionalCost;
                                updateMaterial.VendorQty = item.VendorQty;
                                updateMaterial.IsTaxApply = item.IsTaxApply;
                                updateMaterial.TaxAmount = item.TaxAmount;
                                updateMaterial.SubTotal = item.SubTotal;
                            }
                        }
                    }

                    List<ProjectMaterialDetail> newMaterialAdd = request.ProjectMaterials.Where(p => p.Id == Guid.Empty).Select(p => new ProjectMaterialDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        VendorId = p.VendorId,
                        ItemCodeId = p.ItemCodeId,
                        UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                        Qty = p.Qty,
                        TotalCost = p.TotalCost,
                        RawUnitCost = p.RawUnitCost,
                        ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                        AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        CustomerUOMId = p.CustomerUOMId,
                        AdditionalCost = p.AdditionalCost,
                        VendorQty = p.VendorQty,
                        IsTaxApply = p.IsTaxApply,
                        TaxAmount = p.TaxAmount,
                        SubTotal = p.SubTotal
                    }).ToList();
                    if (newMaterialAdd != null && newMaterialAdd.Count > 0)
                    {
                        db.ProjectMaterialDetail.AddRange(newMaterialAdd);
                    }

                    #endregion

                    #region Remove This below -> Commented Code FOr New History Changes
                    //List<ProjectEmployeeDetail> projectEmployeeDetails = request.ProjectEmployees.Select(p => new ProjectEmployeeDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    ProjectBidItemDetailId = projectTask.Id,
                    //    EmployeeId = p.EmployeeId,
                    //    EmployeeTitleId = p.EmployeeTitleId == Guid.Empty ? null : p.EmployeeTitleId,
                    //    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                    //    AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                    //    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                    //    Hours = p.Hours,
                    //    TotalCost = p.TotalCost,
                    //    RawUnitCost = p.RawUnitCost,
                    //    UnitPrice = p.UnitPrice,
                    //    TotalPrice = p.TotalPrice,
                    //    RefId = p.RefId,
                    //    //ItemCodeId = p.ItemCodeId,
                    //    ItemCodeId = p.isPerDiemSetting == false ? p.ItemCodeId : null,
                    //    PerDiemSettingId = p.isPerDiemSetting == true ? p.ItemCodeId : null,
                    //    IsTaxApply = p.IsTaxApply,
                    //    TaxAmount = p.TaxAmount,
                    //    AdditionalCost = p.AdditionalCost,
                    //    SubTotal = p.SubTotal,
                    //}).ToList();
                    //if (projectEmployeeDetails != null && projectEmployeeDetails.Count > 0)
                    //{
                    //    db.ProjectEmployeeDetail.AddRange(projectEmployeeDetails);
                    //    db.SaveChanges();
                    //}


                    //List<ProjectFleetDetail> projectFleetDetails = request.ProjectFleets.Select(p => new ProjectFleetDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    ProjectBidItemDetailId = projectTask.Id,
                    //    VendorId = p.VendorId,
                    //    //ItemCodeId = p.ItemCodeId,
                    //    AssignAssetId = p.AssignAssetId,
                    //    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                    //    Qty = p.Qty,
                    //    TotalCost = p.TotalCost,
                    //    RawUnitCost = p.RawUnitCost,
                    //    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                    //    AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                    //    UnitPrice = p.UnitPrice,
                    //    TotalPrice = p.TotalPrice,
                    //    RefId = p.RefId,
                    //    ItemCodeId = p.ItemCodeId,
                    //    CustomerUOMId = p.CustomerUOMId,
                    //    AdditionalCost = p.AdditionalCost,
                    //    VendorQty = p.VendorQty,
                    //    IsTaxApply = p.IsTaxApply,
                    //    TaxAmount = p.TaxAmount,
                    //    SubTotal = p.SubTotal,
                    //}).ToList();
                    //if (projectFleetDetails != null && projectFleetDetails.Count > 0)
                    //{
                    //    db.ProjectFleetDetail.AddRange(projectFleetDetails);
                    //    db.SaveChanges();
                    //}

                    //List<ProjectEquipmentDetail> projectEquipmentDetails = request.ProjectEquipments.Select(p => new ProjectEquipmentDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    ProjectBidItemDetailId = projectTask.Id,
                    //    VendorId = p.VendorId,
                    //    ItemCodeId = p.ItemCodeId,
                    //    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                    //    Qty = p.Qty,
                    //    TotalCost = p.TotalCost,
                    //    RawUnitCost = p.RawUnitCost,
                    //    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                    //    AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                    //    UnitPrice = p.UnitPrice,
                    //    TotalPrice = p.TotalPrice,
                    //    CustomerUOMId = p.CustomerUOMId,
                    //    AdditionalCost = p.AdditionalCost,
                    //    VendorQty = p.VendorQty,
                    //    IsTaxApply = p.IsTaxApply,
                    //    TaxAmount = p.TaxAmount,
                    //    SubTotal = p.SubTotal,
                    //}).ToList();
                    //if (projectEquipmentDetails != null && projectEquipmentDetails.Count > 0)
                    //{
                    //    db.ProjectEquipmentDetail.AddRange(projectEquipmentDetails);
                    //    db.SaveChanges();
                    //}

                    //List<ProjectHaulDetail> projectHaulsDetails = request.ProjectHauls.Select(p => new ProjectHaulDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    ProjectBidItemDetailId = projectTask.Id,
                    //    VendorId = p.VendorId,
                    //    ItemCodeId = p.ItemCodeId,
                    //    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                    //    Qty = p.Qty,
                    //    TotalCost = p.TotalCost,
                    //    RawUnitCost = p.RawUnitCost,
                    //    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                    //    AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                    //    UnitPrice = p.UnitPrice,
                    //    TotalPrice = p.TotalPrice,
                    //    CustomerUOMId = p.CustomerUOMId,
                    //    AdditionalCost = p.AdditionalCost,
                    //    VendorQty = p.VendorQty,
                    //    IsTaxApply = p.IsTaxApply,
                    //    TaxAmount = p.TaxAmount,
                    //    SubTotal = p.SubTotal,
                    //}).ToList();
                    //if (projectHaulsDetails != null && projectHaulsDetails.Count > 0)
                    //{
                    //    db.ProjectHaulDetail.AddRange(projectHaulsDetails);
                    //    db.SaveChanges();
                    //}

                    //List<ProjectServiceDetail> projectServiceDetails = request.ProjectServices.Select(p => new ProjectServiceDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    ProjectBidItemDetailId = projectTask.Id,
                    //    VendorId = p.VendorId,
                    //    ItemCodeId = p.ItemCodeId,
                    //    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                    //    Qty = p.Qty,
                    //    TotalCost = p.TotalCost,
                    //    RawUnitCost = p.RawUnitCost,
                    //    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                    //    AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                    //    UnitPrice = p.UnitPrice,
                    //    TotalPrice = p.TotalPrice,
                    //    CustomerUOMId = p.CustomerUOMId,
                    //    AdditionalCost = p.AdditionalCost,
                    //    VendorQty = p.VendorQty,
                    //    IsTaxApply = p.IsTaxApply,
                    //    TaxAmount = p.TaxAmount,
                    //    SubTotal = p.SubTotal,
                    //}).ToList();
                    //if (projectServiceDetails != null && projectServiceDetails.Count > 0)
                    //{
                    //    db.ProjectServiceDetail.AddRange(projectServiceDetails);
                    //    db.SaveChanges();
                    //}

                    //List<ProjectMaterialDetail> projectMaterialDetails = request.ProjectMaterials.Select(p => new ProjectMaterialDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    ProjectBidItemDetailId = projectTask.Id,
                    //    VendorId = p.VendorId,
                    //    ItemCodeId = p.ItemCodeId,
                    //    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                    //    Qty = p.Qty,
                    //    TotalCost = p.TotalCost,
                    //    RawUnitCost = p.RawUnitCost,
                    //    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                    //    AdditionalMarkupPercentage = p.AdditionalMarkupPercentage + p.ExtraMarkupPercentage,
                    //    UnitPrice = p.UnitPrice,
                    //    TotalPrice = p.TotalPrice,
                    //    CustomerUOMId = p.CustomerUOMId,
                    //    AdditionalCost = p.AdditionalCost,
                    //    VendorQty = p.VendorQty,
                    //    IsTaxApply = p.IsTaxApply,
                    //    TaxAmount = p.TaxAmount,
                    //    SubTotal = p.SubTotal,
                    //}).ToList();
                    //if (projectMaterialDetails != null && projectMaterialDetails.Count > 0)
                    //{
                    //    db.ProjectMaterialDetail.AddRange(projectMaterialDetails);
                    //    db.SaveChanges();
                    //} 
                    #endregion

                    #endregion

                    db.SaveChanges(); //Do not remove this


                    #region Asset Section Insert

                    //List<ProjectAssetDetail> projectFleetAssetDetails = request.ProjectFleetAssets.Select(p => new ProjectAssetDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    ProjectBidItemDetailId = projectTask.Id,
                    //    TabType = "Fleet",
                    //    AssignAssetId = p.AssignAssetId,
                    //    Qty = p.Qty,
                    //    RawUnitCost = p.RawUnitCost,
                    //    TotalCost = p.TotalCost,
                    //    CustomerUOMId = p.CustomerUOMId,
                    //    ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                    //    UnitPrice = p.UnitPrice,
                    //    TotalPrice = p.TotalPrice,
                    //    IsTaxApply = p.IsTaxApply,
                    //    AdditionalCost = p.AdditionalCost,
                    //    TaxAmount = p.TaxAmount,
                    //    VendorQty = p.VendorQty,
                    //    SubTotal = p.SubTotal,
                    //}).ToList();
                    //if (projectFleetAssetDetails != null && projectFleetAssetDetails.Count > 0)
                    //{
                    //    db.ProjectAssetDetail.AddRange(projectFleetAssetDetails);
                    //    db.SaveChanges();
                    //}

                    //List<ProjectAssetDetail> projectEquipmentAssets = request.ProjectEquipmentAssets.Select(p => new ProjectAssetDetail
                    //{
                    //    Id = Guid.NewGuid(),
                    //    ProjectId = request.ProjectId,
                    //    ProjectBidItemDetailId = projectTask.Id,
                    //    TabType = "Equipment",
                    //    AssignAssetId = p.AssignAssetId,
                    //    Qty = p.Qty,
                    //    RawUnitCost = p.RawUnitCost,
                    //    TotalCost = p.TotalCost,
                    //    CustomerUOMId = p.CustomerUOMId,
                    //    ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                    //    UnitPrice = p.UnitPrice,
                    //    TotalPrice = p.TotalPrice,
                    //    IsTaxApply = p.IsTaxApply,
                    //    AdditionalCost = p.AdditionalCost,
                    //    TaxAmount = p.TaxAmount,
                    //    VendorQty = p.VendorQty,
                    //    SubTotal = p.SubTotal,
                    //}).ToList();
                    //if (projectEquipmentAssets != null && projectEquipmentAssets.Count > 0)
                    //{
                    //    db.ProjectAssetDetail.AddRange(projectEquipmentAssets);
                    //    db.SaveChanges();
                    //}

                    List<ProjectAssetDetail> projectHaulAssets = request.ProjectHaulAssets.Select(p => new ProjectAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        TabType = "Haul",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (projectHaulAssets != null && projectHaulAssets.Count > 0)
                    {
                        db.ProjectAssetDetail.AddRange(projectHaulAssets);
                        db.SaveChanges();
                    }

                    List<ProjectAssetDetail> projectServiceAssets = request.ProjectServiceAssets.Select(p => new ProjectAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        TabType = "Service",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (projectServiceAssets != null && projectServiceAssets.Count > 0)
                    {
                        db.ProjectAssetDetail.AddRange(projectServiceAssets);
                        db.SaveChanges();
                    }

                    List<ProjectAssetDetail> projectMaterialAssets = request.ProjectMaterialAssets.Select(p => new ProjectAssetDetail
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = request.ProjectId,
                        ProjectBidItemDetailId = projectTask.Id,
                        TabType = "Material",
                        AssignAssetId = p.AssignAssetId,
                        Qty = p.Qty,
                        RawUnitCost = p.RawUnitCost,
                        TotalCost = p.TotalCost,
                        CustomerUOMId = p.CustomerUOMId,
                        ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                        UnitPrice = p.UnitPrice,
                        TotalPrice = p.TotalPrice,
                        IsTaxApply = p.IsTaxApply,
                        AdditionalCost = p.AdditionalCost,
                        TaxAmount = p.TaxAmount,
                        VendorQty = p.VendorQty,
                        SubTotal = p.SubTotal,
                    }).ToList();
                    if (projectMaterialAssets != null && projectMaterialAssets.Count > 0)
                    {
                        db.ProjectAssetDetail.AddRange(projectMaterialAssets);
                        db.SaveChanges();
                    }


                    #endregion

                    #region Update RawUnitCost,UnitPrice,BidItemQty in ProjectBidItem Detail
                    decimal rawUnitCost = 0, unitPrice = 0, totaltax = 0;
                    decimal employeeTotalRawUnitCost = 0, employeeTotalUnitPrice = 0, fleetTotalRawUnitCost = 0, fleetTotalUnitPrice = 0;
                    decimal equipmentTotalRawUnitCost = 0, equipmentTotalUnitPrice = 0, haulTotalRawUnitCost = 0, haulTotalUnitPrice = 0, serviceTotalRawUnitCost = 0, serviceTotalUnitPrice = 0, materialTotalRawUnitCost = 0, materialTotalUnitPrice = 0;
                    decimal emptax = 0, equipmenttax = 0, fleettax = 0, haultax = 0, servicetax = 0, materialtax = 0;
                    List<ProjectEmployeeDetail> employeeTab = db.ProjectEmployeeDetail.Where(p => p.ProjectId == request.ProjectId && p.ProjectBidItemDetailId == projectTask.Id).ToList();
                    if (employeeTab != null)
                    {
                        employeeTotalRawUnitCost = employeeTab.Sum(p => p.TotalCost);
                        employeeTotalUnitPrice = employeeTab.Sum(p => p.TotalPrice);
                        emptax = employeeTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount);
                    }
                    List<ProjectFleetDetail> fleetTab = db.ProjectFleetDetail.Where(p => p.ProjectId == request.ProjectId && p.ProjectBidItemDetailId == projectTask.Id).ToList();
                    if (fleetTab != null)
                    {
                        fleetTotalRawUnitCost = fleetTab.Sum(p => p.TotalCost);
                        fleetTotalUnitPrice = fleetTab.Sum(p => p.TotalPrice);
                        fleettax = fleetTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount);

                    }
                    List<ProjectEquipmentDetail> equipmentTab = db.ProjectEquipmentDetail.Where(p => p.ProjectId == request.ProjectId && p.ProjectBidItemDetailId == projectTask.Id).ToList();
                    if (equipmentTab != null)
                    {
                        equipmentTotalRawUnitCost = equipmentTab.Sum(p => p.TotalCost);
                        equipmentTotalUnitPrice = equipmentTab.Sum(p => p.TotalPrice);
                        equipmenttax = equipmentTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount);

                    }
                    List<ProjectHaulDetail> haulTab = db.ProjectHaulDetail.Where(p => p.ProjectId == request.ProjectId && p.ProjectBidItemDetailId == projectTask.Id).ToList();
                    if (haulTab != null)
                    {
                        haulTotalRawUnitCost = haulTab.Sum(p => p.TotalCost);
                        haulTotalUnitPrice = haulTab.Sum(p => p.TotalPrice);
                        haultax = haulTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount);

                    }
                    List<ProjectServiceDetail> serviceTab = db.ProjectServiceDetail.Where(p => p.ProjectId == request.ProjectId && p.ProjectBidItemDetailId == projectTask.Id).ToList();
                    if (serviceTab != null)
                    {
                        serviceTotalRawUnitCost = serviceTab.Sum(p => p.TotalCost);
                        serviceTotalUnitPrice = serviceTab.Sum(p => p.TotalPrice);
                        servicetax = serviceTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount);

                    }
                    List<ProjectMaterialDetail> materialTab = db.ProjectMaterialDetail.Where(p => p.ProjectId == request.ProjectId && p.ProjectBidItemDetailId == projectTask.Id).ToList();
                    if (materialTab != null)
                    {
                        materialTotalRawUnitCost = materialTab.Sum(p => p.TotalCost);
                        materialTotalUnitPrice = materialTab.Sum(p => p.TotalPrice);
                        materialtax = materialTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount);

                    }

                    #region Asset Tab 
                    decimal allAssetTabTotalRawUnitCost = 0, allAssetTabTotalUnitPrice = 0, allassettax = 0;
                    List<ProjectAssetDetail> allAssetTab = db.ProjectAssetDetail.Where(p => p.ProjectId == request.ProjectId && p.ProjectBidItemDetailId == projectTask.Id).ToList();
                    if (materialTab != null)
                    {
                        allAssetTabTotalRawUnitCost = allAssetTab.Sum(p => p.TotalCost);
                        allAssetTabTotalUnitPrice = allAssetTab.Sum(p => p.TotalPrice);
                        allassettax = allAssetTab.Where(p => p.IsTaxApply == true).Sum(p => p.TaxAmount);
                    }
                    #endregion

                    //other tab also calc....
                    rawUnitCost = employeeTotalRawUnitCost + fleetTotalRawUnitCost + equipmentTotalRawUnitCost + haulTotalRawUnitCost + serviceTotalRawUnitCost + materialTotalRawUnitCost + allAssetTabTotalRawUnitCost;
                    unitPrice = employeeTotalUnitPrice + fleetTotalUnitPrice + equipmentTotalUnitPrice + haulTotalUnitPrice + serviceTotalUnitPrice + materialTotalUnitPrice + allAssetTabTotalUnitPrice;
                    totaltax = emptax + equipmenttax + fleettax + haultax + servicetax + materialtax + allassettax;
                    ProjectBidItemDetail projectBidItem = db.ProjectBidItemDetail.FirstOrDefault(p => p.ProjectId == request.ProjectId && p.BidClassId == request.BidClassId && p.BidItemId == request.BidItemId);
                    if (projectBidItem != null)
                    {
                        projectBidItem.BidItemQty = request.BidItemQty;
                        projectBidItem.RawUnitCost = rawUnitCost;
                        projectBidItem.UnitPrice = unitPrice;
                        projectBidItem.TotalPrice = unitPrice * request.BidItemQty;
                        projectBidItem.TotalTax = totaltax;
                    }
                    db.SaveChanges(); //Do not Remove this
                    #endregion

                    #region Update Main Project TotalRawUnitCost and TotalPriceToCustomer
                    decimal totalRawUnitCost = db.ProjectBidItemDetail.Where(p => p.ProjectId == request.ProjectId).Sum(p => p.RawUnitCost * p.BidItemQty);
                    decimal totalPriceToCustomer = db.ProjectBidItemDetail.Where(p => p.ProjectId == request.ProjectId).Sum(p => p.UnitPrice * p.BidItemQty);
                    Project project = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId);
                    if (project != null)
                    {
                        project.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        project.CustomerApprovedSatus = (int)ApprovedStatusEnum.Pending;
                        project.TotalRawUnitCost = totalRawUnitCost;
                        project.TotalPriceToCustomer = totalPriceToCustomer;
                        project.ApprovedStatus = (int)ApprovedStatusEnum.Pending; // New Code
                        project.UpdatedBy = request.UpdatedBy;
                        project.UpdatedDate = request.UpdatedDate;
                        db.Entry(project).State = EntityState.Modified;
                    }
                    #endregion

                    #region ProjectBidItem Save AS Template 
                    if (request.SaveAsTemplate == "Yes")
                    {
                        ProjectTemplates projectTemplates = db.ProjectTemplates.FirstOrDefault(p => p.TemplateName == request.TemplateName);
                        if (projectTemplates != null)
                        {
                            projectTemplates.ProjectId = projectTemplates.ProjectId;
                            projectTemplates.BidClassId = request.BidClassId;
                            projectTemplates.BidItemId = request.BidItemId;
                            projectTemplates.BidItemQty = request.BidItemQty;
                            projectTemplates.TemplateName = request.TemplateName;
                            db.Entry(projectTemplates).State = EntityState.Modified;
                        }
                        else
                        {
                            projectTemplates = new ProjectTemplates
                            {
                                Id = Guid.NewGuid(),
                                ProjectId = project.ProjectId,
                                BidClassId = request.BidClassId,
                                BidItemId = request.BidItemId,
                                BidItemQty = request.BidItemQty,
                                TemplateName = request.TemplateName
                            };
                            db.ProjectTemplates.Add(projectTemplates);
                        }
                    }
                    #endregion

                    db.SaveChanges();  //Do Not Remove This
                    transaction.Commit();

                    response.Message = $"Bid Job {CommonString.SaveMsg}";
                    response.Data = request.ProjectId;

                    // New Code
                    _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ProjectQuotesApproval, project.ProjectId.ToString(), request.UpdatedBy, changesMadeBy, request.ProjectId == Guid.Empty ? false : true);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ProjectRepo SaveProjectJobItems - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Bid Job {CommonString.SaveFailedMsg}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo SaveProjectJobItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bid Job {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel GetEmployeeRateForProject(Guid projectId, Guid employeeId, Guid itemCodeId, Guid UOMForCustomerAndVendorId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ProjectEmployeeRateViewModel projectEmployeeRateViewModel;

                string UOMType = string.Empty;
                if (UOMForCustomerAndVendorId != Guid.Empty)
                {
                    UOMType = (from uomcv in db.UOMforCustomerAndVendor
                               join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                               where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == UOMForCustomerAndVendorId
                               select uomt.MeasureTypeName).FirstOrDefault();
                }

                Employee user = db.Employee.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ID == employeeId);
                decimal payRollRate = 0;
                EmployeePayrollSetting userPayroll = db.EmployeePayrollSetting.FirstOrDefault(p => p.EmployeeId == user.ID);
                if (userPayroll == null)
                    payRollRate = 0;
                else
                    //payRollRate = userPayroll.RegularPayType == (int)PayrollEnums.RegularPayType.Hourly || userPayroll.RegularPayType == (int)PayrollEnums.RegularPayType.HourlyContract ? userPayroll.RegularPayRate : 0;
                    payRollRate = userPayroll.HourlyPayRate.HasValue ? userPayroll.HourlyPayRate.Value : 0;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project.IsRateFromMarkup)   // RawUnit Cost + MarkUP = UnitPrice
                {
                    if (UOMForCustomerAndVendorId != Guid.Empty)
                    {
                        var UOMPayrollType = db.UOMforCustomerAndVendor.FirstOrDefault(p => p.Id == UOMForCustomerAndVendorId).UnitOfMeasureName;
                        if (userPayroll == null)
                            payRollRate = 0;
                        else
                            payRollRate = UOMPayrollType.ToLower().Contains("hourly") ? userPayroll.HourlyPayRate.HasValue ? userPayroll.HourlyPayRate.Value : 0 : userPayroll.DayRatePayRate.HasValue ? userPayroll.DayRatePayRate.Value : 0;
                    }
                    else
                    {
                        payRollRate = 0;
                    }
                    decimal rawUnitCost = payRollRate;
                    decimal finalUnitPrice = 0;
                    decimal unitprice = rawUnitCost * project.ProfitMarginPercentage / 100;
                    unitprice += rawUnitCost * project.TaxRatePercentage / 100;
                    unitprice += rawUnitCost * project.OverHeadRatePercentage / 100;
                    unitprice += rawUnitCost * project.BondRatePercentage / 100;
                    //unitprice = rawUnitCost + unitprice;
                    if (extraMarkup > 0)
                    {
                        decimal beforeExtraMarkupUnitPrice = rawUnitCost + unitprice;
                        decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                        finalUnitPrice = beforeExtraMarkupUnitPrice + afterExtraMarkupUnitPrice;
                    }
                    else
                    {
                        finalUnitPrice = rawUnitCost + unitprice;
                    }

                    projectEmployeeRateViewModel = new ProjectEmployeeRateViewModel
                    {
                        EmployeeId = user.ID,
                        EmployeTitleId = user.EmployeeTitleId,
                        EmployeeName = user.FirstName + ' ' + user.LastName,
                        PayRollRate = payRollRate,
                        Rate = finalUnitPrice,
                        EmployeeItemId = (from u in db.Employee
                                          join e in db.EmployeeTitle on u.EmployeeTitleId equals e.EmployeeTitleId
                                          join i in db.ItemCode on e.EmployeeTitleName equals i.ItemDescription
                                          join ic in db.ItemCategory on i.ItemCategoryId equals ic.ItemCategoryId
                                          where u.ID == employeeId && i.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.ItemCategoryName.ToLower() == "employee"
                                          select i.ItemCodeId).FirstOrDefault(),
                        UOMType = UOMType
                    };
                    //projectEmployeeRateViewModel.EmployeeItemId = (from u in db.Users
                    //                                               join e in db.EmployeeTitle on u.EmployeeTitleId equals e.EmployeeTitleId
                    //                                               join i in db.ItemCode on e.EmployeeTitleName equals i.ItemDescription
                    //                                               join ic in db.ItemCategory on i.ItemCategoryId equals ic.ItemCategoryId
                    //                                               where u.ID == employeeId && i.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.ItemCategoryName.ToLower() == "employee"
                    //                                               select i.ItemCodeId).FirstOrDefault();

                    response.Data = projectEmployeeRateViewModel;
                    response.Message = $"Get Employee Rate For Project success.";
                }
                else     // From Customer Pricesheet 
                {
                    CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == project.CustomerId);
                    if (customerPriceSheet != null)
                    {
                        //projectEmployeeRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                        //                                join ic in db.ItemCode on cpd.ItemCodeId equals ic.ItemCodeId
                        //                                where ic.Status==(int)ApprovedStatusEnum.Approved && ic.Status==(int)StatusEnum.Active  
                        //                                join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                        //                                where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                        //                                where cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                        //                                && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                        //                                && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId && cpd.ItemCodeId == itemCodeId
                        //                                select new ProjectEmployeeRateViewModel()
                        //                                {
                        //                                    EmployeeId = user.ID,
                        //                                    EmployeTitleId = user.EmployeeTitleId,
                        //                                    EmployeeName = user.FirstName + ' ' + user.LastName,
                        //                                    PayRollRate = payRollRate,
                        //                                    Rate = cpd.Price
                        //                                }).FirstOrDefault();
                        projectEmployeeRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                        join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                        where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        where cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        && cpd.IsDeleted == false
                                                        && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                        && cpd.ItemCodeId == itemCodeId && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId
                                                        select new ProjectEmployeeRateViewModel()
                                                        {
                                                            EmployeeId = user.ID,
                                                            EmployeTitleId = user.EmployeeTitleId,
                                                            EmployeeName = user.FirstName + ' ' + user.LastName,
                                                            PayRollRate = payRollRate,
                                                            Rate = cpd.Price
                                                        }).FirstOrDefault();
                        if (projectEmployeeRateViewModel == null)
                        {
                            #region Default Price Sheet Rate
                            projectEmployeeRateViewModel = new ProjectEmployeeRateViewModel
                            {
                                EmployeeId = user.ID,
                                EmployeTitleId = user.EmployeeTitleId,
                                EmployeeName = user.FirstName + ' ' + user.LastName,
                                PayRollRate = payRollRate,
                                Rate = 0,
                                UOMType = UOMType
                            };
                            #endregion
                        }
                        else
                        {
                            if (extraMarkup > 0)
                            {
                                decimal beforeExtraMarkupUnitPrice = projectEmployeeRateViewModel.Rate;
                                decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                                projectEmployeeRateViewModel.Rate = projectEmployeeRateViewModel.Rate + afterExtraMarkupUnitPrice;
                            }
                            projectEmployeeRateViewModel.UOMType = UOMType;
                        }
                    }
                    else
                    {
                        #region Default Price Sheet Rate
                        projectEmployeeRateViewModel = new ProjectEmployeeRateViewModel
                        {
                            EmployeeId = user.ID,
                            EmployeTitleId = user.EmployeeTitleId,
                            EmployeeName = user.FirstName + ' ' + user.LastName,
                            PayRollRate = payRollRate,
                            Rate = 0,
                            UOMType = UOMType

                        };
                        #endregion
                    }
                    //projectEmployeeRateViewModel.EmployeeItemId = (from u in db.Users
                    //                                               join e in db.EmployeeTitle on u.EmployeeTitleId equals e.EmployeeTitleId
                    //                                               join i in db.ItemCode on e.EmployeeTitleName equals i.ItemDescription
                    //                                               join ic in db.ItemCategory on i.ItemCategoryId equals ic.ItemCategoryId
                    //                                               where u.ID == employeeId && i.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.ItemCategoryName.ToLower() == "employee"
                    //                                               select i.ItemCodeId).FirstOrDefault();

                    response.Data = projectEmployeeRateViewModel;
                    response.Message = $"Get Employee Rate For Project success.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetEmployeeRateForProject - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get EmployeeRate For Project failed.";
            }
            return response;
        }

        public ApiResponseModel GetEmployeeTitle(Guid employeeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProjectEmployeeRateViewModel projectEmployeeRateViewModel = new ProjectEmployeeRateViewModel();

                projectEmployeeRateViewModel.EmployeeItemId = (from u in db.Employee
                                                               join e in db.EmployeeTitle on u.EmployeeTitleId equals e.EmployeeTitleId
                                                               join i in db.ItemCode on e.EmployeeTitleName equals i.ItemDescription
                                                               join ic in db.ItemCategory on i.ItemCategoryId equals ic.ItemCategoryId
                                                               where u.ID == employeeId && i.ApprovedStatus == (int)ApprovedStatusEnum.Approved && ic.ItemCategoryName.ToLower() == "employee"
                                                               select i.ItemCodeId).FirstOrDefault();

                response.Data = projectEmployeeRateViewModel;
                response.Message = $"Get Employee Title For Project success.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetEmployeeTitle - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get Employee Title For Project failed.";
            }
            return response;
        }


        public ApiResponseModel FillItemDescription(long vendorId, string jobTicketCategory) //Old Code
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> listOfItemDescription = new List<SelectListItem>();
                if (jobTicketCategory == "Fleet")
                {
                    listOfItemDescription = (from ic in db.ItemCode
                                             join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                             where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                             pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                             && ic.Status == (int)StatusEnum.Active && pci.VendorId == vendorId
                                             orderby ic.ItemDescription
                                             select new SelectListItem()
                                             {
                                                 Text = ic.ItemDescription,
                                                 Value = ic.ItemCodeId.ToString(),
                                             }).Distinct().ToList();
                    if (listOfItemDescription == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = listOfItemDescription;
                    }
                }
                else
                {
                    listOfItemDescription = (from ic in db.ItemCode
                                             join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                             join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                             join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                             where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                             pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                             && ic.Status == (int)StatusEnum.Active && pci.VendorId == vendorId
                                             && jtc.Name.Trim() == jobTicketCategory.Trim()
                                             select new SelectListItem()
                                             {
                                                 Text = ic.ItemDescription,
                                                 Value = ic.ItemCodeId.ToString(),
                                             }).Distinct().ToList();
                    if (listOfItemDescription == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                        response.Data = new List<SelectListItem>();
                    }
                    else
                    {
                        response.Data = listOfItemDescription;
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo FillItemDescription - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillItemDescription failed.";
                response.Data = new List<SelectListItem>();
            }
            return response;
        }

        public ApiResponseModel FillVendorUOM(long vendorId, string jobTicketCateogy) //new Code
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                VendorItemAndVendorUOM vendorItemAndVendorUOM = new VendorItemAndVendorUOM();
                #region Old Code
                vendorItemAndVendorUOM.ListOfItem = (from ic in db.ItemCode
                                                     join pci in db.ItemPriceCostInfo on ic.ItemCodeId equals pci.ItemCodeId
                                                     join psm in db.PriceSheetMaster on ic.ItemCategoryId equals psm.CategoryId
                                                     join jtc in db.JobTicketCategory on psm.JobTicketCategoryId equals jtc.Id
                                                     where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                     pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     && ic.Status == (int)StatusEnum.Active && pci.VendorId == vendorId
                                                     && jtc.Name.Trim() == jobTicketCateogy.Trim()
                                                     select new SelectListItem()
                                                     {
                                                         Text = ic.ItemName,
                                                         Value = ic.ItemCodeId.ToString(),
                                                     }).Distinct().ToList();
                #endregion
                vendorItemAndVendorUOM.ListOfVendorUOM = (from uomcv in db.UOMforCustomerAndVendor
                                                              //join a in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals a.UnitOfMeasureId into aa
                                                              //from uom in aa.DefaultIfEmpty()
                                                          where uomcv.Status == (int)StatusEnum.Active
                                                         && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                         && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                                          orderby uomcv.CreatedDate
                                                          select new SelectListItem()
                                                          {
                                                              Text = uomcv.UnitOfMeasureName,
                                                              Value = uomcv.Id.ToString(),
                                                          }).ToList();
                response.Data = vendorItemAndVendorUOM;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo FillVendorUOM - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"FillVendorUOM failed.";
            }
            return response;
        }

        public ApiResponseModel GetUnitPriceForItem(Guid projectId, long vendorId, Guid itemId, Guid vendorUOMId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            ProjectQuoteUOMTypeModel pqUOMTypeModel = new ProjectQuoteUOMTypeModel();

            try
            {
                string UOMType = string.Empty;
                if (customerUOMId != Guid.Empty)
                {
                    UOMType = (from uomcv in db.UOMforCustomerAndVendor
                               join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                               where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == customerUOMId
                               select uomt.MeasureTypeName).FirstOrDefault();
                }

                long customerId = db.Project.FirstOrDefault(p => p.ProjectId == projectId).CustomerId;
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ItemCodeId == itemId);

                if (itemCode == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Item Code record not found.";
                    return response;
                }

                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"No Project found.";
                    return response;
                }
                if (project.IsRateFromMarkup)   // Is MarkUp Selected
                {
                    decimal rawUnitCost = (from ic in db.ItemCode
                                           join ipi in db.ItemPriceCostInfo on ic.ItemCodeId equals ipi.ItemCodeId
                                           where ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 && ic.Status == (int)StatusEnum.Active
                                                 && ipi.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 && ipi.VendorId == vendorId && ipi.ItemCodeId == itemId && ipi.UOMforCustomerAndVendorId == vendorUOMId
                                           select ipi.Price).FirstOrDefault();
                    decimal unitprice = rawUnitCost * project.ProfitMarginPercentage / 100;
                    unitprice += rawUnitCost * project.TaxRatePercentage / 100;
                    unitprice += rawUnitCost * project.OverHeadRatePercentage / 100;
                    unitprice += rawUnitCost * project.BondRatePercentage / 100;
                    if (extraMarkup > 0)
                    {
                        decimal beforeExtraMarkupUnitPrice = rawUnitCost + unitprice;
                        decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                        pqUOMTypeModel.UnitPrice = beforeExtraMarkupUnitPrice + afterExtraMarkupUnitPrice;
                        pqUOMTypeModel.UOMType = UOMType;

                        response.Data = pqUOMTypeModel;
                    }
                    else
                    {
                        pqUOMTypeModel.UnitPrice = rawUnitCost + unitprice;
                        pqUOMTypeModel.UOMType = UOMType;

                        response.Data = pqUOMTypeModel;
                    }
                    response.Message = "GetUnitPriceForItem Success.";
                }
                else
                {
                    if (itemCode.IsCustomerRate)  // Is Customer PriceSheet Selected
                    {
                        CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                        if (customerPriceSheet != null)
                        {
                            decimal unitPrice = (from cpd in db.CustomerPriceSheetDetail
                                                 join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                 where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 where cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 && cpd.IsDeleted == false
                                                 && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                 && cpd.ItemCodeId == itemCode.ItemCodeId && cpd.UOMForCustomerAndVendorId == customerUOMId
                                                 select
                                                           cpd.Price
                                                       ).FirstOrDefault();
                            if (extraMarkup > 0)
                            {
                                decimal beforeExtraMarkupUnitPrice = unitPrice;
                                decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                                pqUOMTypeModel.UnitPrice = unitPrice + afterExtraMarkupUnitPrice;
                                pqUOMTypeModel.UOMType = UOMType;

                                response.Data = pqUOMTypeModel;
                            }
                            else
                            {
                                pqUOMTypeModel.UnitPrice = unitPrice;
                                pqUOMTypeModel.UOMType = UOMType;

                                response.Data = pqUOMTypeModel;
                            }
                            response.Message = "GetUnitPriceForItem Success.";
                        }
                        else
                        {
                            pqUOMTypeModel.UnitPrice = 0;
                            pqUOMTypeModel.UOMType = UOMType;

                            response.Data = pqUOMTypeModel;
                            response.Message = "GetUnitPriceForItem Success.";
                        }
                    }
                    else
                    {
                        pqUOMTypeModel.UnitPrice = 0;
                        pqUOMTypeModel.UOMType = UOMType;

                        response.Data = pqUOMTypeModel;
                        response.Message = "GetUnitPriceForItem Success.";
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetUnitPriceForItem - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                pqUOMTypeModel.UnitPrice = 0;
                pqUOMTypeModel.UOMType = string.Empty;
                response.Data = pqUOMTypeModel;
            }
            return response;
        }

        public ApiResponseModel GetItemRateForProject(Guid projectId, long vendorId, Guid assignAssetId, Guid UOMForCustomerAndVendorId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                decimal unitPrice = 0, rawUnitCost = 0;
                long customerId = db.Project.FirstOrDefault(p => p.ProjectId == projectId).CustomerId;
                AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(p => p.IsDeleted == false && p.Id == assignAssetId);
                if (assignAsset == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Asset not found.";
                    return response;
                }
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == assignAsset.ItemCodeId && p.Status != (int)StatusEnum.Deleted && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved);
                if (itemCode != null && itemCode.IsCustomerRate == true)
                {
                    CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                    if (customerPriceSheet != null)
                    {
                        ItemClassRateViewModel itemClassRateViewModel = (from cpd in db.CustomerPriceSheetDetail
                                                                         join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                                         where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                         where
                                                                         //cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                                                                         cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                                         && cpd.UOMForCustomerAndVendorId == UOMForCustomerAndVendorId && cpd.ItemCodeId == assignAsset.ItemCodeId
                                                                         select new ItemClassRateViewModel()
                                                                         {
                                                                             Rate = cpd.Price
                                                                         }).FirstOrDefault();
                        if (itemClassRateViewModel == null)
                        {
                            unitPrice = 0;
                        }
                        else
                        {
                            unitPrice = itemClassRateViewModel.Rate;
                            DisplyItemPriceDetail itemRawUnitRates = (from pci in db.ItemPriceCostInfo
                                                                      join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                                      join a in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals a.Id into aa
                                                                      from uomcv in aa.DefaultIfEmpty()
                                                                          //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                          //join uomcv in db.UOMforCustomerAndVendor on uom.UnitOfMeasureId equals uomcv.UnitOfMeasureId
                                                                      where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      where pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                      && ic.Status == (int)StatusEnum.Active
                                                                      && pci.ItemCodeId == assignAsset.ItemCodeId
                                                                      && pci.VendorId == vendorId
                                                                      && uomcv.Id == UOMForCustomerAndVendorId
                                                                      orderby uomcv.UnitOfMeasureName
                                                                      select new DisplyItemPriceDetail
                                                                      {
                                                                          UnitOfMeasureId = pci.UOMforCustomerAndVendorId,
                                                                          Price = pci.Price,
                                                                          UnitOfMeasureName = uomcv.UnitOfMeasureName
                                                                      }).FirstOrDefault();
                            if (itemRawUnitRates != null)
                            {
                                rawUnitCost = itemRawUnitRates.Price;
                            }
                        }
                    }
                    else
                    {
                        unitPrice = 0;
                    }
                }
                else
                {
                    DisplyItemPriceDetail itemRawUnitRates = (from pci in db.ItemPriceCostInfo
                                                              join ic in db.ItemCode on pci.ItemCodeId equals ic.ItemCodeId
                                                              join a in db.UOMforCustomerAndVendor on pci.UOMforCustomerAndVendorId equals a.Id into aa
                                                              from uomcv in aa.DefaultIfEmpty()
                                                                  //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                                  //join uomcv in db.UOMforCustomerAndVendor on uom.UnitOfMeasureId equals uomcv.UnitOfMeasureId
                                                              where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              where pci.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              && ic.Status == (int)StatusEnum.Active
                                                              && pci.ItemCodeId == assignAsset.ItemCodeId
                                                              && pci.VendorId == vendorId
                                                              && uomcv.Id == UOMForCustomerAndVendorId
                                                              orderby uomcv.UnitOfMeasureName
                                                              select new DisplyItemPriceDetail
                                                              {
                                                                  UnitOfMeasureId = pci.UOMforCustomerAndVendorId,
                                                                  Price = pci.Price,
                                                                  UnitOfMeasureName = uomcv.UnitOfMeasureName
                                                              }).FirstOrDefault();
                    if (itemRawUnitRates == null)
                    {
                        rawUnitCost = 0;
                    }
                    else
                    {
                        rawUnitCost = itemRawUnitRates.Price;
                    }
                }
                response.Data = new ProjectItemRateResponse { RawUnitCost = rawUnitCost, UnitPrice = unitPrice };
                response.Message = $"GetItemClassRateForProject success.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetItemClassRateForProject - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"GetItemClassRateForProject failed.";
            }
            return response;
        }
        public decimal GetTaxPercentage(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            try
            {
                string jobClassType = db.JobClassType.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.JobClassTypeId == jobClassTypeId)?.TaxApplicable;
                if (!string.IsNullOrEmpty(jobClassType) || jobClassType == "Yes")
                {
                    Customer customer = db.Customer.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                    if (customer != null)
                    {
                        if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
                        {
                            if (customer.CityId == null)
                            {
                                return 0;
                            }
                            else
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == customer.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    return jobTicketTaxMaster.TotalTaxPercentage;
                                }
                                else
                                {
                                    return 0;
                                }
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
                        {
                            LeaseLocation leaseLocation = db.LeaseLocation.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.LeaseLocationId == leaseLocationId);
                            if (leaseLocation != null && leaseLocation.CityId != null)
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == leaseLocation.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    return jobTicketTaxMaster.TotalTaxPercentage;
                                }
                                else
                                {
                                    return 0;
                                }
                            }
                            else
                            {
                                return 0;
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
                        {
                            BranchLocation branchLocation = db.BranchLocation.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.BranchId == branchLocationId);
                            if (branchLocation != null && branchLocation.CityId != null)
                            {
                                JobTicketTaxMaster jobTicketTaxMaster = db.JobTicketTaxMaster.FirstOrDefault(p => p.CityId == branchLocation.CityId);
                                if (jobTicketTaxMaster != null)
                                {
                                    return jobTicketTaxMaster.TotalTaxPercentage;
                                }
                                else
                                {
                                    return 0;
                                }
                            }
                            else
                            {
                                return 0;
                            }
                        }
                        else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                        {
                            CustomTaxRatesMaster customTaxRatesMaster = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.Id == customer.CustomTaxRatesId);
                            if (customTaxRatesMaster != null)
                            {
                                return customTaxRatesMaster.TaxPercentage;
                            }
                            else
                            {
                                return 0;
                            }
                        }
                    }
                    else
                    {
                        return 0;
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetTaxPercentage - {ex}");
                return 0;
            }
        }
        public ApiResponseModel AddProjectJobItems(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                //var customer = (from cst in db.Customer
                //                where cst.Status == (int)StatusEnum.Active && cst.CustomerId == project.CustomerId
                //                select cst).FirstOrDefault();
                //decimal taxPercentage = 0;

                //taxPercentage = GetTaxPercentage(project.CustomerId, jobClassTypeId, project.LeaseLocationId, branchLocationId);

                ProjectJobItemsViewModel projectJobItems = new ProjectJobItemsViewModel
                {
                    ProjectId = projectId,
                    ProfitMargin = project.ProfitMarginPercentage,
                    OverheadRate = project.OverHeadRatePercentage,
                    TaxRate = project.TaxRatePercentage,
                    BondRate = project.BondRatePercentage,
                    IsRateFromMarkup = project.IsRateFromMarkup,
                    BidItemQty = 1,
                    //CustomerSalesTaxTypeId = customer.CustomerSalesTaxTypeId,
                    ListOfBidClass = (from cst in db.BidClassMaster
                                      where cst.Status == (int)StatusEnum.Active
                                      orderby cst.BidClassName
                                      select new SelectListItem()
                                      {
                                          Text = cst.BidClassName,
                                          Value = cst.BidClassId.ToString(),
                                      }).ToList(),
                    ListOfSaveAsTemplate = yesNoList,
                    ListOfTemplate = (from cst in db.ProjectTemplates
                                      orderby cst.TemplateName
                                      select new SelectListItem()
                                      {
                                          Text = cst.TemplateName,
                                          Value = cst.Id.ToString(),
                                      }).ToList(),
                    TaxApplicable = project.TaxApplicable,
                    TaxPercentage = project.TaxPercentage,
                    CustomerId = project.CustomerId,

                    //ListOfCustomTaxRates = (from ctm in db.CustomTaxRatesMaster
                    //                        where ctm.Status == (int)StatusEnum.Active
                    //                        orderby ctm.CustomTaxName
                    //                        select new SelectListItem()
                    //                        {
                    //                            Text = ctm.CustomTaxName,
                    //                            Value = ctm.Id.ToString()
                    //                        }).ToList()

                };
                response.Data = projectJobItems;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddProjectJobItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"AddProjectJobItems failed.";
            }
            return response;
        }

        public ApiResponseModel ProjectBidItemList(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                bool isSaveAsDraft = false;
                int project = db.Project.FirstOrDefault(p => p.ProjectId == projectId).ApprovedStatus;
                if (project == (int)ApprovedStatusEnum.Draft)
                {
                    isSaveAsDraft = true;
                }
                else
                {
                    isSaveAsDraft = false;
                }
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ProjectDetailViewModel projectDetail = new ProjectDetailViewModel
                {
                    ProjectId = projectId,
                    IsSaveAsDraft = isSaveAsDraft,
                    ListOfTemplate = (from m in db.ProjectTaskTemplate
                                      orderby m.TemplateName
                                      select new SelectListItem
                                      {
                                          Text = m.TemplateName,
                                          Value = m.Id.ToString()
                                      }).ToList(),
                    ListOfSaveAsTemplate = yesNoList
                };
                db.LoadStoredProc("dbo.SP_DataTable_ProjectBidItemList")
                    .WithSqlParam("ProjectId", projectId)
                   .ExecuteStoredProc((handler) =>
                   {
                       projectDetail.projectBidItemListViewModels = handler.ReadToList<ProjectBidItemListViewModel>().ToList();
                   });
                if (projectDetail == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                else
                {
                    response.Data = projectDetail;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo ProjectBidItemList - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"ProjectBidItemList failed.";
            }
            return response;
        }

        public ApiResponseModel UpdateProjectStatus(ProjectDetailViewModel request, Guid updatedBy, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                using IDbContextTransaction transaction = db.Database.BeginTransaction();
                try
                {
                    Project project = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId);
                    if (project != null)
                    {
                        #region Save AS Template 
                        if (request.SaveAsTemplate == "Yes")
                        {
                            ProjectTaskTemplate projectTaskTemplate = db.ProjectTaskTemplate.FirstOrDefault(p => p.TemplateName == request.TemplateName);
                            if (projectTaskTemplate != null)
                            {
                                projectTaskTemplate.ProjectId = request.ProjectId;
                                projectTaskTemplate.TemplateName = request.TemplateName;
                                db.Entry(projectTaskTemplate).State = EntityState.Modified;
                            }
                            else
                            {
                                projectTaskTemplate = new ProjectTaskTemplate
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = project.ProjectId,
                                    TemplateName = request.TemplateName
                                };
                                db.ProjectTaskTemplate.Add(projectTaskTemplate);
                            }
                        }
                        #endregion

                        #region Copy Template Project Data To Current Project
                        decimal totalMarkupPer = 0;
                        totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                        if (request.TemplateProjectId != Guid.Empty)
                        {
                            #region Remove Delete Table Data 

                            List<ProjectEmployeeDetail> oldProjectEmployeeDetail = (from ed in db.ProjectEmployeeDetail
                                                                                    where ed.ProjectId == request.ProjectId
                                                                                    select ed).ToList();
                            if (oldProjectEmployeeDetail != null && oldProjectEmployeeDetail.Count > 0)
                            {
                                db.ProjectEmployeeDetail.RemoveRange(oldProjectEmployeeDetail);
                                db.SaveChanges();
                            }
                            //List<ProjectContractEmployeeDetail> oldProjectContractEmployeeDetail = (from ed in db.ProjectContractEmployeeDetail
                            //                                                                        where ed.ProjectId == request.ProjectId
                            //                                                                        select ed).ToList();
                            //if (oldProjectContractEmployeeDetail != null && oldProjectContractEmployeeDetail.Count > 0)
                            //{
                            //    db.ProjectContractEmployeeDetail.RemoveRange(oldProjectContractEmployeeDetail);
                            //    db.SaveChanges();
                            //}
                            List<ProjectFleetDetail> oldProjectFleetDetail = (from ed in db.ProjectFleetDetail
                                                                              where ed.ProjectId == request.ProjectId
                                                                              select ed).ToList();
                            if (oldProjectFleetDetail != null && oldProjectFleetDetail.Count > 0)
                            {
                                db.ProjectFleetDetail.RemoveRange(oldProjectFleetDetail);
                            }
                            List<ProjectEquipmentDetail> oldProjectEquipmentDetail = (from ed in db.ProjectEquipmentDetail
                                                                                      where ed.ProjectId == request.ProjectId
                                                                                      select ed).ToList();
                            if (oldProjectEquipmentDetail != null && oldProjectEquipmentDetail.Count > 0)
                            {
                                db.ProjectEquipmentDetail.RemoveRange(oldProjectEquipmentDetail);
                                db.SaveChanges();
                            }
                            List<ProjectHaulDetail> oldProjectHaulDetail = (from ed in db.ProjectHaulDetail
                                                                            where ed.ProjectId == request.ProjectId
                                                                            select ed).ToList();
                            if (oldProjectHaulDetail != null && oldProjectHaulDetail.Count > 0)
                            {
                                db.ProjectHaulDetail.RemoveRange(oldProjectHaulDetail);
                                db.SaveChanges();
                            }
                            List<ProjectServiceDetail> oldProjectServiceDetail = (from ed in db.ProjectServiceDetail
                                                                                  where ed.ProjectId == request.ProjectId
                                                                                  select ed).ToList();
                            if (oldProjectServiceDetail != null && oldProjectServiceDetail.Count > 0)
                            {
                                db.ProjectServiceDetail.RemoveRange(oldProjectServiceDetail);
                                db.SaveChanges();
                            }
                            List<ProjectMaterialDetail> oldProjectMaterialDetail = (from ed in db.ProjectMaterialDetail
                                                                                    where ed.ProjectId == request.ProjectId
                                                                                    select ed).ToList();
                            if (oldProjectMaterialDetail != null && oldProjectMaterialDetail.Count > 0)
                            {
                                db.ProjectMaterialDetail.RemoveRange(oldProjectMaterialDetail);
                                db.SaveChanges();
                            }

                            List<ProjectAssetDetail> oldProjectAssetDetail = (from ed in db.ProjectAssetDetail
                                                                              where ed.ProjectId == request.ProjectId
                                                                              select ed).ToList();
                            if (oldProjectAssetDetail != null && oldProjectAssetDetail.Count > 0)
                            {
                                db.ProjectAssetDetail.RemoveRange(oldProjectAssetDetail);
                                db.SaveChanges();
                            }

                            #region Remove Old ProjectBidItemDetail
                            List<ProjectBidItemDetail> oldProjectBidItemDetail = db.ProjectBidItemDetail.Where(p => p.ProjectId == request.ProjectId).ToList();
                            if (oldProjectBidItemDetail != null && oldProjectBidItemDetail.Count > 0)
                            {
                                db.ProjectBidItemDetail.RemoveRange(oldProjectBidItemDetail);
                                db.SaveChanges();
                            }
                            #endregion

                            #endregion

                            foreach (ProjectBidItemListViewModel item in request.projectBidItemListViewModels)
                            {
                                #region Insert In Detail Table
                                ProjectBidItemDetail projectTask = new ProjectBidItemDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = request.ProjectId,
                                    BidClassId = item.BidClassId,
                                    BidItemId = item.BidItemId,
                                    BidItemQty = item.BidItemQty,
                                    RawUnitCost = item.RawUnitCost,
                                    UnitPrice = item.UnitPrice,
                                    TotalPrice = item.BidItemQty * item.UnitPrice
                                };
                                db.ProjectBidItemDetail.Add(projectTask);
                                db.SaveChanges();
                                List<ProjectEmployeeDetail> projectEmployeeDetails = db.ProjectEmployeeDetail.Where(p => p.ProjectBidItemDetailId == item.Id).Select(p => new ProjectEmployeeDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = request.ProjectId,
                                    ProjectBidItemDetailId = projectTask.Id,
                                    EmployeeTitleId = p.EmployeeTitleId,
                                    EmployeeId = p.EmployeeId,
                                    PerDiemSettingId = p.PerDiemSettingId,
                                    ItemCodeId = p.ItemCodeId,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    Hours = p.Hours,
                                    RawUnitCost = p.RawUnitCost,
                                    AdditionalCost = p.AdditionalCost,
                                    TotalCost = p.TotalCost,
                                    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    SubTotal = p.SubTotal,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    TotalPrice = p.TotalPrice,
                                }).ToList();
                                if (projectEmployeeDetails != null && projectEmployeeDetails.Count > 0)
                                {
                                    db.ProjectEmployeeDetail.AddRange(projectEmployeeDetails);
                                }

                                List<ProjectFleetDetail> projectFleetDetails = db.ProjectFleetDetail.Where(p => p.ProjectBidItemDetailId == item.Id).Select(p => new ProjectFleetDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = request.ProjectId,
                                    ProjectBidItemDetailId = projectTask.Id,
                                    VendorId = p.VendorId,
                                    //ItemCodeId = p.ItemCodeId,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    ItemCodeId = p.ItemCodeId,
                                    SubTotal = p.SubTotal,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AssignAssetId = p.AssignAssetId,
                                    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId
                                }).ToList();
                                if (projectFleetDetails != null && projectFleetDetails.Count > 0)
                                {
                                    db.ProjectFleetDetail.AddRange(projectFleetDetails);
                                    db.SaveChanges();
                                }
                                List<ProjectEquipmentDetail> projectEquipmentDetails = db.ProjectEquipmentDetail.Where(p => p.ProjectBidItemDetailId == item.Id).Select(p => new ProjectEquipmentDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = request.ProjectId,
                                    ProjectBidItemDetailId = projectTask.Id,
                                    VendorId = p.VendorId,
                                    ItemCodeId = p.ItemCodeId,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    SubTotal = p.SubTotal
                                }).ToList();
                                if (projectEquipmentDetails != null && projectEquipmentDetails.Count > 0)
                                {
                                    db.ProjectEquipmentDetail.AddRange(projectEquipmentDetails);
                                    db.SaveChanges();
                                }
                                List<ProjectHaulDetail> projectHaulsDetails = db.ProjectHaulDetail.Where(p => p.ProjectBidItemDetailId == item.Id).Select(p => new ProjectHaulDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = request.ProjectId,
                                    ProjectBidItemDetailId = projectTask.Id,
                                    VendorId = p.VendorId,
                                    ItemCodeId = p.ItemCodeId,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    SubTotal = p.SubTotal
                                }).ToList();
                                if (projectHaulsDetails != null && projectHaulsDetails.Count > 0)
                                {
                                    db.ProjectHaulDetail.AddRange(projectHaulsDetails);
                                    db.SaveChanges();
                                }
                                List<ProjectServiceDetail> projectServiceDetails = db.ProjectServiceDetail.Where(p => p.ProjectBidItemDetailId == item.Id).Select(p => new ProjectServiceDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = request.ProjectId,
                                    ProjectBidItemDetailId = projectTask.Id,
                                    VendorId = p.VendorId,
                                    ItemCodeId = p.ItemCodeId,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    SubTotal = p.SubTotal
                                }).ToList();
                                if (projectServiceDetails != null && projectServiceDetails.Count > 0)
                                {
                                    db.ProjectServiceDetail.AddRange(projectServiceDetails);
                                    db.SaveChanges();
                                }
                                List<ProjectMaterialDetail> projectMaterialDetails = db.ProjectMaterialDetail.Where(p => p.ProjectBidItemDetailId == item.Id).Select(p => new ProjectMaterialDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = request.ProjectId,
                                    ProjectBidItemDetailId = projectTask.Id,
                                    VendorId = p.VendorId,
                                    ItemCodeId = p.ItemCodeId,
                                    Qty = p.Qty,
                                    TotalCost = p.TotalCost,
                                    RawUnitCost = p.RawUnitCost,
                                    ExtraMarkupPercentage = p.ExtraMarkupPercentage,
                                    AdditionalMarkupPercentage = totalMarkupPer,
                                    UOMForCustomerAndVendorId = p.UOMForCustomerAndVendorId,
                                    UnitPrice = p.UnitPrice,
                                    TotalPrice = p.TotalPrice,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    VendorQty = p.VendorQty,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    SubTotal = p.SubTotal
                                }).ToList();
                                if (projectMaterialDetails != null && projectMaterialDetails.Count > 0)
                                {
                                    db.ProjectMaterialDetail.AddRange(projectMaterialDetails);
                                    db.SaveChanges();
                                }

                                List<ProjectAssetDetail> projectAssetDetails = db.ProjectAssetDetail.Where(p => p.ProjectBidItemDetailId == item.Id).Select(p => new ProjectAssetDetail
                                {
                                    Id = Guid.NewGuid(),
                                    ProjectId = request.ProjectId,
                                    TabType = p.TabType,
                                    ProjectBidItemDetailId = projectTask.Id,
                                    AssignAssetId = p.AssignAssetId,
                                    VendorQty = p.VendorQty,
                                    RawUnitCost = p.RawUnitCost,
                                    TotalCost = p.TotalCost,
                                    AdditionalCost = p.AdditionalCost,
                                    CustomerUOMId = p.CustomerUOMId,
                                    Qty = p.Qty,
                                    UnitPrice = p.UnitPrice,
                                    ExtraMarkUpPercentage = p.ExtraMarkUpPercentage,
                                    SubTotal = p.SubTotal,
                                    IsTaxApply = p.IsTaxApply,
                                    TaxAmount = p.TaxAmount,
                                    TotalPrice = p.TotalPrice
                                }).ToList();
                                if (projectAssetDetails != null && projectAssetDetails.Count > 0)
                                {
                                    db.ProjectAssetDetail.AddRange(projectAssetDetails);
                                    db.SaveChanges();
                                }

                                #endregion

                                #region Update Main Project TotalRawUnitCost and TotalPriceToCustomer

                                Project updateProject = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId);
                                if (updateProject != null)
                                {
                                    updateProject.TotalRawUnitCost = request.TotalRawUnitCost;
                                    updateProject.TotalPriceToCustomer = request.TotalPriceToCustomer;
                                    db.Entry(updateProject).State = EntityState.Modified;
                                }
                                db.SaveChanges();
                                #endregion
                            }
                        }

                        #endregion

                        var projectQuoteBidItems = db.ProjectBidItemDetail.Where(p => p.ProjectId == project.ProjectId).Count();

                        if (request.IsSaveAsDraft || projectQuoteBidItems == 0)
                        {
                            project.ApprovedStatus = (int)ApprovedStatusEnum.Draft;
                        }
                        else
                        {
                            project.ApprovedStatus = (int)ApprovedStatusEnum.Pending;
                        }
                        project.CustomerApprovedSatus = (int)ApprovedStatusEnum.Pending;
                        project.UpdatedBy = updatedBy;
                        project.UpdatedDate = DateTime.UtcNow;
                        db.Entry(project).State = EntityState.Modified;
                        db.SaveChanges();
                        response.Message = "Project Updated Successfully.";
                        transaction.Commit();

                        if (!request.IsSaveAsDraft || projectQuoteBidItems > 0)
                        {
                            _commonRepo.CheckApprovalRequestRulesAppliedOrNot(CommonString.ProjectQuotesApproval, project.ProjectId.ToString(), updatedBy, changesMadeBy, request.ProjectId == Guid.Empty ? false : true);
                        }
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = CommonString.NoRecordFound;
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError($"ProjectRepo UpdateProjectStatus - {ex}");
                    response.Code = (int)HttpStatusCode.InternalServerError;
                    response.Message = $"Project update failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo UpdateProjectStatus - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Project update failed.";
            }
            return response;
        }

        public ApiResponseModel EditProjectJobItems(Guid projectId, Guid bidClassId, Guid bidItemId, Guid templateProjectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };

                decimal totalMarkupPer = 0;
                Guid idToLoadProject = projectId;
                if (templateProjectId != Guid.Empty)
                    idToLoadProject = templateProjectId;
                //Project project = db.Project.FirstOrDefault(p => p.ProjectId == idToLoadProject); //TODO: Old Code TO Remove
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                var customer = (from cst in db.Customer
                                where cst.Status == (int)StatusEnum.Active && cst.CustomerId == project.CustomerId
                                select cst).FirstOrDefault();
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                ProjectBidItemDetail projectBidItemDetail = db.ProjectBidItemDetail.FirstOrDefault(p => p.ProjectId == idToLoadProject && p.BidClassId == bidClassId && p.BidItemId == bidItemId);
                ProjectJobItemsViewModel projectJobItems = new ProjectJobItemsViewModel
                {
                    ProjectId = projectId,
                    TemplateProjectId = templateProjectId,
                    ProfitMargin = project.ProfitMarginPercentage,
                    OverheadRate = project.OverHeadRatePercentage,
                    TaxRate = project.TaxRatePercentage,
                    BondRate = project.BondRatePercentage,
                    IsRateFromMarkup = project.IsRateFromMarkup,
                    BidClassId = projectBidItemDetail.BidClassId,
                    BidItemId = projectBidItemDetail.BidItemId,
                    BidItemQty = projectBidItemDetail.BidItemQty,
                    Id = projectBidItemDetail.Id,
                    TaxApplicable = project.TaxApplicable,
                    TaxPercentage = project.TaxPercentage,
                    NetProfitMarkup = projectBidItemDetail.NetProfitMarkup,
                    NetProfitMargin = projectBidItemDetail.NetProfitMargin,
                    CustomerId = project.CustomerId,
                    //CustomerSalesTaxTypeId = customer.CustomerSalesTaxTypeId,
                };
                if (projectJobItems != null)
                {
                    bool isSameCustomer = false;
                    bool isRateFromMarkUpSameInBoth = false;
                    if (templateProjectId != Guid.Empty)
                    {
                        Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == templateProjectId);
                        if (project.CustomerId == templateProject.CustomerId)
                        {
                            isSameCustomer = true;
                            if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                            {
                                isRateFromMarkUpSameInBoth = true;
                            }
                        }
                    }
                    else // Because The Default Current Project Prices Loaded so  
                    {
                        isSameCustomer = true;
                        isRateFromMarkUpSameInBoth = true;
                    }



                    projectJobItems.ProjectEmployees = (from ped in db.ProjectEmployeeDetail
                                                        join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                        join usr in db.Employee on ped.EmployeeId equals usr.ID
                                                        //join a in db.EmployeeTitle on ped.EmployeeTitleId equals a.EmployeeTitleId into aa
                                                        //from title in aa.DefaultIfEmpty()
                                                        join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId into dd
                                                        from ic in dd.DefaultIfEmpty()
                                                        where (ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved || ic == null)
                                                        join ps in db.PerDiemSetting on ped.PerDiemSettingId equals ps.Id into ee
                                                        from ps in ee.DefaultIfEmpty()
                                                        join b in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals b.Id into bb
                                                        from uomcv in bb.DefaultIfEmpty()
                                                        where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                        join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                        from uomt in ff.DefaultIfEmpty()
                                                            //join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
                                                            //from uom in cc.DefaultIfEmpty()
                                                            //join itm in db.ItemCode on ped.ItemCodeId equals itm.ItemCodeId
                                                            //where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        where ped.ProjectId == idToLoadProject && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                        select new ProjectEmployeeDetailViewModel
                                                        {
                                                            Id = ped.Id,
                                                            ProjectId = ped.ProjectId,
                                                            EmployeeId = ped.EmployeeId,
                                                            EmployeeTitleId = ped.EmployeeTitleId,
                                                            EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                            EmployeeTitleName = ic.ItemDescription != null ? ic.ItemDescription : ps.Name,
                                                            Hours = ped.Hours,
                                                            UOMForCustomerAndVendorId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UOMForCustomerAndVendorId : null,
                                                            ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                            RateTypeName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcv.UnitOfMeasureName : "",
                                                            RawUnitCost = ped.RawUnitCost,
                                                            TotalCost = ped.TotalCost,
                                                            UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                            TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                            ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                            AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                            //AdditionalMarkup = additionalMarkUp,
                                                            RefId = ped.RefId,
                                                            ItemCodeId = ped.ItemCodeId != null ? ped.ItemCodeId : ped.PerDiemSettingId,
                                                            EmployeeItemName = ic.ItemDescription,
                                                            IsRateFromMarkup = projectJobItems.IsRateFromMarkup,
                                                            IsTaxApply = ped.IsTaxApply,
                                                            TaxAmount = ped.TaxAmount,
                                                            AdditionalCost = ped.AdditionalCost,
                                                            isPerDiemSetting = ped.PerDiemSettingId == null ? false : true,
                                                            SubTotal = ped.SubTotal,
                                                            UOMType = uomt.MeasureTypeName
                                                        }).ToList();


                    //projectJobItems.ProjectContractEmployees = (from ped in db.ProjectContractEmployeeDetail
                    //                                            join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                    //                                            join usr in db.Users on ped.EmployeeId equals usr.ID
                    //                                            join a in db.EmployeeTitle on ped.EmployeeTitleId equals a.EmployeeTitleId into aa
                    //                                            from title in aa.DefaultIfEmpty()
                    //                                            join b in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals b.Id into bb
                    //                                            from uomcv in bb.DefaultIfEmpty()
                    //                                            where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                    //                                            join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
                    //                                            from uom in cc.DefaultIfEmpty()
                    //                                            where ped.ProjectId == idToLoadProject && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                    //                                            select new ProjectContractEmployeeDetailViewModel
                    //                                            {
                    //                                                Id = ped.Id,
                    //                                                ProjectId = ped.ProjectId,
                    //                                                EmployeeId = ped.EmployeeId,
                    //                                                EmployeeTitleId = ped.EmployeeTitleId,
                    //                                                EmployeeName = usr.FirstName + ' ' + usr.LastName,
                    //                                                EmployeeTitleName = title.EmployeeTitleName,
                    //                                                Hours = ped.Hours,
                    //                                                UOMForCustomerAndVendorId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UOMForCustomerAndVendorId : null,
                    //                                                ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                    //                                                RateTypeName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uom.UnitOfMeasureName : "",
                    //                                                RawUnitCost = ped.RawUnitCost,
                    //                                                TotalCost = ped.TotalCost,
                    //                                                UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                    //                                                TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                    //                                                ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                    //                                                AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                    //                                                //AdditionalMarkup = additionalMarkUp,
                    //                                                RefId = ped.RefId,
                    //                                                IsRateFromMarkup = projectJobItems.IsRateFromMarkup
                    //                                            }).ToList();
                    projectJobItems.ProjectFleets = (from ped in db.ProjectFleetDetail
                                                     join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                     join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                     join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                     where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                     join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                     from vm in bb.DefaultIfEmpty()
                                                     join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                     from uomcst in cc.DefaultIfEmpty()
                                                     where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                     join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                     from uomt in ff.DefaultIfEmpty()
                                                     join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                     from cstuomt in cst.DefaultIfEmpty()
                                                         //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                         //from cstUOM in dd.DefaultIfEmpty()
                                                     where ped.ProjectId == idToLoadProject && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                     select new ProjectFleetDetailViewModel
                                                     {
                                                         Id = ped.Id,
                                                         ProjectId = ped.ProjectId,
                                                         VendorId = ped.VendorId,
                                                         VendorName = vm.VendorName,
                                                         ItemCodeId = ped.ItemCodeId,
                                                         ItemDescription = ic.ItemDescription,
                                                         Qty = ped.Qty,
                                                         RateTypeName = uomcv.UnitOfMeasureName,
                                                         UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                         ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                         RawUnitCost = ped.RawUnitCost,
                                                         TotalCost = ped.TotalCost,
                                                         UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                         TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                         ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                         AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                         CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                         CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                         //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                         //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                         IsRateFromMarkup = projectJobItems.IsRateFromMarkup,
                                                         //AdditionalMarkup = additionalMarkUp
                                                         AdditionalCost = ped.AdditionalCost,
                                                         VendorQty = ped.VendorQty,
                                                         IsTaxApply = ped.IsTaxApply,
                                                         TaxAmount = ped.TaxAmount,
                                                         SubTotal = ped.SubTotal,
                                                         UOMType = cstuomt.MeasureTypeName,
                                                         VendorUOMType = uomt.MeasureTypeName
                                                     }).ToList();
                    projectJobItems.ProjectEquipments = (from ped in db.ProjectEquipmentDetail
                                                         join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                         join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                         join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                         where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                         join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                         from vm in bb.DefaultIfEmpty()
                                                         join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                         from uomcst in cc.DefaultIfEmpty()
                                                         where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                         //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                         //from cstUOM in dd.DefaultIfEmpty()
                                                         join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                         from uomt in ff.DefaultIfEmpty()
                                                         join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                         from cstuomt in cst.DefaultIfEmpty()
                                                         where ped.ProjectId == idToLoadProject && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                         select new ProjectEquipmentDetailViewModel
                                                         {
                                                             Id = ped.Id,
                                                             ProjectId = ped.ProjectId,
                                                             VendorId = ped.VendorId,
                                                             VendorName = vm.VendorName,
                                                             ItemCodeId = ped.ItemCodeId,
                                                             ItemDescription = ic.ItemDescription,
                                                             Qty = ped.Qty,
                                                             RateTypeName = uomcv.UnitOfMeasureName,
                                                             UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                             ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                             RawUnitCost = ped.RawUnitCost,
                                                             TotalCost = ped.TotalCost,
                                                             UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                             TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                             ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                             AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                             CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                             CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                             //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                             //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                             IsRateFromMarkup = projectJobItems.IsRateFromMarkup,
                                                             AdditionalCost = ped.AdditionalCost,
                                                             VendorQty = ped.VendorQty,
                                                             IsTaxApply = ped.IsTaxApply,
                                                             TaxAmount = ped.TaxAmount,
                                                             SubTotal = ped.SubTotal,
                                                             UOMType = cstuomt.MeasureTypeName,
                                                             VendorUOMType = uomt.MeasureTypeName
                                                         }).ToList();
                    projectJobItems.ProjectHauls = (from ped in db.ProjectHaulDetail
                                                    join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                    join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                    join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                    where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                    //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                    join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                    from vm in bb.DefaultIfEmpty()
                                                    join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                    from uomcst in cc.DefaultIfEmpty()
                                                    where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                    //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                    //from cstUOM in dd.DefaultIfEmpty()
                                                    join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                    from uomt in ff.DefaultIfEmpty()
                                                    join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                    from cstuomt in cst.DefaultIfEmpty()
                                                    where ped.ProjectId == idToLoadProject && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                    select new ProjectHaulDetailViewModel
                                                    {
                                                        Id = ped.Id,
                                                        ProjectId = ped.ProjectId,
                                                        VendorId = ped.VendorId,
                                                        VendorName = vm.VendorName,
                                                        ItemCodeId = ped.ItemCodeId,
                                                        ItemDescription = ic.ItemDescription,
                                                        Qty = ped.Qty,
                                                        UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                        ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                        RateTypeName = uomcv.UnitOfMeasureName,
                                                        RawUnitCost = ped.RawUnitCost,
                                                        TotalCost = ped.TotalCost,
                                                        UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                        TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                        ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                        AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                        CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                        CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                        //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                        //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                        IsRateFromMarkup = projectJobItems.IsRateFromMarkup,
                                                        AdditionalCost = ped.AdditionalCost,
                                                        VendorQty = ped.VendorQty,
                                                        IsTaxApply = ped.IsTaxApply,
                                                        TaxAmount = ped.TaxAmount,
                                                        SubTotal = ped.SubTotal,
                                                        UOMType = cstuomt.MeasureTypeName,
                                                        VendorUOMType = uomt.MeasureTypeName
                                                    }).ToList();
                    projectJobItems.ProjectServices = (from ped in db.ProjectServiceDetail
                                                       join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                       join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                       join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                       where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                       //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                       join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                       from vm in bb.DefaultIfEmpty()
                                                       join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                       from uomcst in cc.DefaultIfEmpty()
                                                       where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                       //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                       //from cstUOM in dd.DefaultIfEmpty()
                                                       join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                       from uomt in ff.DefaultIfEmpty()
                                                       join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                       from cstuomt in cst.DefaultIfEmpty()
                                                       where ped.ProjectId == idToLoadProject && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                       select new ProjectServiceDetailViewModel
                                                       {
                                                           Id = ped.Id,
                                                           ProjectId = ped.ProjectId,
                                                           VendorId = ped.VendorId,
                                                           VendorName = vm.VendorName,
                                                           ItemCodeId = ped.ItemCodeId,
                                                           ItemDescription = ic.ItemDescription,
                                                           Qty = ped.Qty,
                                                           UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                           ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                           RateTypeName = uomcv.UnitOfMeasureName,
                                                           RawUnitCost = ped.RawUnitCost,
                                                           TotalCost = ped.TotalCost,
                                                           UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                           TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                           ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                           AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                           CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                           CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                           //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                           //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                           IsRateFromMarkup = projectJobItems.IsRateFromMarkup,
                                                           AdditionalCost = ped.AdditionalCost,
                                                           VendorQty = ped.VendorQty,
                                                           IsTaxApply = ped.IsTaxApply,
                                                           TaxAmount = ped.TaxAmount,
                                                           SubTotal = ped.SubTotal,
                                                           UOMType = cstuomt.MeasureTypeName,
                                                           VendorUOMType = uomt.MeasureTypeName
                                                       }).ToList();
                    projectJobItems.ProjectMaterials = (from ped in db.ProjectMaterialDetail
                                                        join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                        join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                        join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                        where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                        join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                        from vm in bb.DefaultIfEmpty()
                                                        join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                        from uomcst in cc.DefaultIfEmpty()
                                                        where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                        //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                        //from cstUOM in dd.DefaultIfEmpty()
                                                        join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId into ff
                                                        from uomt in ff.DefaultIfEmpty()
                                                        join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                        from cstuomt in cst.DefaultIfEmpty()
                                                        where ped.ProjectId == idToLoadProject && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                        select new ProjectMaterialDetailViewModel
                                                        {
                                                            Id = ped.Id,
                                                            ProjectId = ped.ProjectId,
                                                            VendorId = ped.VendorId,
                                                            VendorName = vm.VendorName,
                                                            ItemCodeId = ped.ItemCodeId,
                                                            ItemDescription = ic.ItemDescription,
                                                            Qty = ped.Qty,
                                                            UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                            ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                            RateTypeName = uomcv.UnitOfMeasureName,
                                                            RawUnitCost = ped.RawUnitCost,
                                                            TotalCost = ped.TotalCost,
                                                            UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                            TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                            ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                            AdditionalMarkupPercentage = ped.AdditionalMarkupPercentage,
                                                            CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                            CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                            //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                            //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                            IsRateFromMarkup = projectJobItems.IsRateFromMarkup,
                                                            AdditionalCost = ped.AdditionalCost,
                                                            VendorQty = ped.VendorQty,
                                                            IsTaxApply = ped.IsTaxApply,
                                                            TaxAmount = ped.TaxAmount,
                                                            SubTotal = ped.SubTotal,
                                                            UOMType = cstuomt.MeasureTypeName,
                                                            VendorUOMType = uomt.MeasureTypeName
                                                        }).ToList();

                    List<int> AssetEventAndStatusIds = new List<int> { 0, 2, 4, 7, 9, 12 };

                    projectJobItems.ProjectFleetAssets = (from p in db.ProjectAssetDetail
                                                          join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                          join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                          from uomcst in cc.DefaultIfEmpty()
                                                          where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                          //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                          //from cstUOM in dd.DefaultIfEmpty()
                                                          join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                          join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                          where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                          join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                          from po in bb.DefaultIfEmpty()
                                                          join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                          from ac in aa.DefaultIfEmpty()
                                                          where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                                                          //&& ast.AssetEventAndStatusId == 0
                                                          && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                          && ast.IsDeleted == false
                                                          join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                          from cstuomt in cst.DefaultIfEmpty()
                                                          where p.ProjectId == idToLoadProject && p.TabType == "Fleet" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                          select new ProjectAssetDetailViewModel
                                                          {
                                                              Id = p.Id,
                                                              ProjectId = p.ProjectId,
                                                              ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                              TabType = p.TabType,
                                                              AssignAssetId = p.AssignAssetId,
                                                              Qty = p.Qty,
                                                              RawUnitCost = p.RawUnitCost,
                                                              TotalCost = p.TotalCost,
                                                              CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                              ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                              UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                              TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                              IsRateFromMarkup = project.IsRateFromMarkup,
                                                              //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                              CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                              //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                              AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                              AdditionalCost = p.AdditionalCost,
                                                              VendorQty = p.VendorQty,
                                                              IsTaxApply = p.IsTaxApply,
                                                              TaxAmount = p.TaxAmount,
                                                              SubTotal = p.SubTotal,
                                                              AssetUOMType = cstuomt.MeasureTypeName
                                                          }).ToList();

                    projectJobItems.ProjectEquipmentAssets = (from p in db.ProjectAssetDetail
                                                              join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                              join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                              from uomcst in cc.DefaultIfEmpty()
                                                              where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                              //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                              //from cstUOM in dd.DefaultIfEmpty()
                                                              join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                              join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                              where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                              join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                              from po in bb.DefaultIfEmpty()
                                                              join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                              from ac in aa.DefaultIfEmpty()
                                                              where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "equipment"
                                                              //&& ast.AssetEventAndStatusId == 0
                                                              && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                              && ast.IsDeleted == false
                                                              join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                              from cstuomt in cst.DefaultIfEmpty()
                                                              where p.ProjectId == idToLoadProject && p.TabType == "Equipment" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                              select new ProjectAssetDetailViewModel
                                                              {
                                                                  Id = p.Id,
                                                                  ProjectId = p.ProjectId,
                                                                  ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                                  TabType = p.TabType,
                                                                  AssignAssetId = p.AssignAssetId,
                                                                  Qty = p.Qty,
                                                                  RawUnitCost = p.RawUnitCost,
                                                                  TotalCost = p.TotalCost,
                                                                  CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                  ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                  UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                  TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                  IsRateFromMarkup = project.IsRateFromMarkup,
                                                                  //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                                  CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                  //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                                  AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                  AdditionalCost = p.AdditionalCost,
                                                                  VendorQty = p.VendorQty,
                                                                  IsTaxApply = p.IsTaxApply,
                                                                  TaxAmount = p.TaxAmount,
                                                                  SubTotal = p.SubTotal,
                                                                  AssetUOMType = cstuomt.MeasureTypeName
                                                              }).ToList();

                    //projectJobItems.ProjectHaulAssets = (from p in db.ProjectAssetDetail
                    //                                     join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                    //                                     join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                    //                                     from uomcst in cc.DefaultIfEmpty()
                    //                                     where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                    //                                     join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                    //                                     from cstUOM in dd.DefaultIfEmpty()
                    //                                     join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                    //                                     join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                    //                                     where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                    //                                     join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                    //                                     from po in bb.DefaultIfEmpty()
                    //                                     join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                    //                                     from ac in aa.DefaultIfEmpty()
                    //                                     where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "haul"
                    //                                     && ast.AssetEventAndStatusId == 0
                    //                                     && ast.IsDeleted == false
                    //                                     where p.ProjectId == idToLoadProject && p.TabType == "Haul" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                    //                                     select new ProjectAssetDetailViewModel
                    //                                     {
                    //                                         Id = p.Id,
                    //                                         ProjectId = p.ProjectId,
                    //                                         ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                    //                                         TabType = p.TabType,
                    //                                         AssignAssetId = p.AssignAssetId,
                    //                                         Qty = p.Qty,
                    //                                         RawUnitCost = p.RawUnitCost,
                    //                                         TotalCost = p.TotalCost,
                    //                                         CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                    //                                         ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                    //                                         UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                    //                                         TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                    //                                         IsRateFromMarkup = project.IsRateFromMarkup,
                    //                                         //CustomerUOMName = cstUOM.UnitOfMeasureName,
                    //                                         CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? cstUOM.UnitOfMeasureName : "",
                    //                                         //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                    //                                         AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                    //                                         AdditionalCost = p.AdditionalCost,
                    //                                         VendorQty = p.VendorQty,
                    //                                         IsTaxApply = p.IsTaxApply,
                    //                                         TaxAmount = p.TaxAmount
                    //                                     }).ToList();

                    projectJobItems.ProjectHaulAssets = (from p in db.ProjectAssetDetail
                                                         join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                         join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                         from uomcst in cc.DefaultIfEmpty()
                                                         where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                         //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                         //from cstUOM in dd.DefaultIfEmpty()
                                                         join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                         join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                         where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                         from po in bb.DefaultIfEmpty()
                                                         join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                         from ac in aa.DefaultIfEmpty()
                                                         where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower().Trim() == "haul"
                                                         //&& ast.AssetEventAndStatusId == 0
                                                         && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                         && ast.IsDeleted == false
                                                         join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                         from cstuomt in cst.DefaultIfEmpty()
                                                         where p.ProjectId == idToLoadProject && p.TabType == "Haul" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                         select new ProjectAssetDetailViewModel
                                                         {
                                                             Id = p.Id,
                                                             ProjectId = p.ProjectId,
                                                             ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                             TabType = p.TabType,
                                                             AssignAssetId = p.AssignAssetId,
                                                             Qty = p.Qty,
                                                             RawUnitCost = p.RawUnitCost,
                                                             TotalCost = p.TotalCost,
                                                             CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                             ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                             UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                             TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                             IsRateFromMarkup = project.IsRateFromMarkup,
                                                             //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                             CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                             //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                             AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                             AdditionalCost = p.AdditionalCost,
                                                             VendorQty = p.VendorQty,
                                                             IsTaxApply = p.IsTaxApply,
                                                             TaxAmount = p.TaxAmount,
                                                             SubTotal = p.SubTotal,
                                                             AssetUOMType = cstuomt.MeasureTypeName
                                                         }).ToList();


                    projectJobItems.ProjectServiceAssets = (from p in db.ProjectAssetDetail
                                                            join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                            join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                            from uomcst in cc.DefaultIfEmpty()
                                                            where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                            //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                            //from cstUOM in dd.DefaultIfEmpty()
                                                            join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                            join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                            where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                            join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                            from po in bb.DefaultIfEmpty()
                                                            join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                            from ac in aa.DefaultIfEmpty()
                                                            where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "service"
                                                            //&& ast.AssetEventAndStatusId == 0
                                                            && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                            && ast.IsDeleted == false
                                                            join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                            from cstuomt in cst.DefaultIfEmpty()
                                                            where p.ProjectId == idToLoadProject && p.TabType == "Service" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                            select new ProjectAssetDetailViewModel
                                                            {
                                                                Id = p.Id,
                                                                ProjectId = p.ProjectId,
                                                                ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                                TabType = p.TabType,
                                                                AssignAssetId = p.AssignAssetId,
                                                                Qty = p.Qty,
                                                                RawUnitCost = p.RawUnitCost,
                                                                TotalCost = p.TotalCost,
                                                                CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                IsRateFromMarkup = project.IsRateFromMarkup,
                                                                //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                                CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                                AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                AdditionalCost = p.AdditionalCost,
                                                                VendorQty = p.VendorQty,
                                                                IsTaxApply = p.IsTaxApply,
                                                                TaxAmount = p.TaxAmount,
                                                                SubTotal = p.SubTotal,
                                                                AssetUOMType = cstuomt.MeasureTypeName
                                                            }).ToList();

                    projectJobItems.ProjectMaterialAssets = (from p in db.ProjectAssetDetail
                                                             join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                             join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                             from uomcst in cc.DefaultIfEmpty()
                                                             where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                             ////join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                             ////from cstUOM in dd.DefaultIfEmpty()
                                                             join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                             join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                             where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                             join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                             from po in bb.DefaultIfEmpty()
                                                             join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                             from ac in aa.DefaultIfEmpty()
                                                             where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "material"
                                                             //&& ast.AssetEventAndStatusId == 0
                                                             && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                             && ast.IsDeleted == false
                                                             join cstuomt in db.UnitOfMeasureTypeMaster on uomcst.MeasureTypeId equals cstuomt.MeasureTypeId into cst
                                                             from cstuomt in cst.DefaultIfEmpty()
                                                             where p.ProjectId == idToLoadProject && p.TabType == "Material" && pbi.BidClassId == bidClassId && pbi.BidItemId == bidItemId
                                                             select new ProjectAssetDetailViewModel
                                                             {
                                                                 Id = p.Id,
                                                                 ProjectId = p.ProjectId,
                                                                 ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                                 TabType = p.TabType,
                                                                 AssignAssetId = p.AssignAssetId,
                                                                 Qty = p.Qty,
                                                                 RawUnitCost = p.RawUnitCost,
                                                                 TotalCost = p.TotalCost,
                                                                 CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                                 ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                                 UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                                 TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                                 IsRateFromMarkup = project.IsRateFromMarkup,
                                                                 //CustomerUOMName = cstUOM.UnitOfMeasureName,
                                                                 CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                                 //CustomerUOMName = templateProjectId != Guid.Empty ? "" : cstUOM.UnitOfMeasureName,
                                                                 AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                                 AdditionalCost = p.AdditionalCost,
                                                                 VendorQty = p.VendorQty,
                                                                 IsTaxApply = p.IsTaxApply,
                                                                 TaxAmount = p.TaxAmount,
                                                                 SubTotal = p.SubTotal,
                                                                 AssetUOMType = cstuomt.MeasureTypeName
                                                             }).ToList();

                    projectJobItems.ListOfBidClass = (from cst in db.BidClassMaster
                                                      where cst.Status == (int)StatusEnum.Active
                                                      orderby cst.BidClassName
                                                      select new SelectListItem()
                                                      {
                                                          Text = cst.BidClassName,
                                                          Value = cst.BidClassId.ToString(),
                                                      }).ToList();
                    projectJobItems.ListOfBidItem = (from cst in db.BidItemMaster
                                                     where cst.Status == (int)StatusEnum.Active
                                                     && cst.BidClassId == projectBidItemDetail.BidClassId
                                                     orderby cst.BidItemName
                                                     select new SelectListItem()
                                                     {
                                                         Text = cst.BidItemName,
                                                         Value = cst.BidItemId.ToString(),
                                                     }).ToList();
                    projectJobItems.ListOfSaveAsTemplate = yesNoList;
                    projectJobItems.ListOfTemplate = (from cst in db.ProjectTemplates
                                                      orderby cst.TemplateName
                                                      select new SelectListItem()
                                                      {
                                                          Text = cst.TemplateName,
                                                          Value = cst.Id.ToString(),
                                                      }).ToList();
                    //projectJobItems.ListOfCustomTaxRates = (from ctm in db.CustomTaxRatesMaster
                    //                                        where ctm.Status == (int)StatusEnum.Active
                    //                                        orderby ctm.CustomTaxName
                    //                                        select new SelectListItem()
                    //                                        {
                    //                                            Text = ctm.CustomTaxName,
                    //                                            Value = ctm.Id.ToString()
                    //                                        }).ToList();
                }
                response.Data = projectJobItems;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo EditProjectJobItems - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Edit Project Job Items failed.";
            }
            return response;
        }

        //old method
        public ApiResponseModel ChangeCustomerApprovedStatus(ApproveRejectViewModel request, Guid adminUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                UserModel userRequiredInfo = (from a in db.Users
                                              where a.Status == (int)StatusEnum.Active
                                               && a.ID == adminUserId
                                              select new UserModel
                                              {
                                                  FullName = a.FirstName + ' ' + a.LastName,
                                                  userRoles = (from ua in db.UserRoleMapping
                                                               join r in db.Role on ua.RoleId equals r.RoleId
                                                               where ua.UserId == adminUserId
                                                               select r.RoleName
                                                                                ).ToList(),
                                              }).FirstOrDefault();
                if (userRequiredInfo == null || userRequiredInfo.userRoles == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                //if (userRequiredInfo.userRoles.Contains("Super Admin")) //If Sub-admin Then add One more condition
                //{
                Project project = db.Project.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ProjectId == request.Id);
                if (project != null)
                {
                    project.CustomerApprovedSatus = request.ApprovedStatus;
                    project.CustomerQuoteApproverName = userRequiredInfo.FullName;
                    //project.CustomerRejectReason = request.RejectReason;
                    project.CustomerRejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                    project.CustomerReceiveDate = DateTime.Now;
                    db.Entry(project).State = EntityState.Modified;

                    #region Manage History Table - Inserting Record

                    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                    ProjectHistory projectHistory = new ProjectHistory()
                    {
                        ProjectHistoryId = Guid.NewGuid(),
                        ProjectId = project.ProjectId,
                        EffectDate = DateTime.Now,
                        Action = approvedStatusText,
                        ChangesMadeBy = userRequiredInfo.FullName,
                        Notes = string.Empty,
                    };
                    db.ProjectHistory.Add(projectHistory);

                    #endregion

                    db.SaveChanges();
                    //response.Message = $"Project Customer Approved Status changed to {approvedStatusText} successfully.";
                    response.Message = $"Project Quote {approvedStatusText} for Customer successfully.";

                    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\ProjectsQuotesCustomer.html";
                    string readdata = File.ReadAllText(path);
                    var body = "";
                    string replaceReason = Regex.Replace(readdata, "@ProjectsQuotesCustomer_Review", approvedStatusText);

                    if ((int)ApprovedStatusEnum.Approved == request.ApprovedStatus)
                    {
                        var approved = " The Project <b>" + project.ProjectName + "(" + project.ProjectNumber + ")" + "</b> is approved from Customer side by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", approved);
                    }
                    else
                    {
                        string rejectReason = request.RejectReason;
                        var rejected = " The Project <b>" + project.ProjectName + "(" + project.ProjectNumber + ")" + "</b> is rejected from Customer side because <b>" + rejectReason + "</b> by <b>" + userRequiredInfo.FullName + ".";
                        body = Regex.Replace(replaceReason, "@STATUS", rejected);
                    }

                    string subject = "Project Customer Review";
                    var review = db.EmailNoticeRecipients.Where(p => p.Action == "ProjectsQuotesCustomer").Select(p => p.Emails).FirstOrDefault();
                    //var emailsend = _emailHelper.SendEmail(review, subject, body, "Rogue Energy Service");

                    BackgroundJob.Enqueue(() => SendEmail(review, subject, body, "Rogue Energy Service"));
                    //SendEmail(review, subject, body, "Rogue Energy Service");
                }
                else
                {
                    response.Message = "Project Quote needs to be approved before Customer approval or rejection.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                //}
                //else
                //{
                //    response.Message = "Only Admin User can approve or reject the Project or Quote.";
                //    response.Code = (int)HttpStatusCode.Forbidden;
                //}
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo ChangeCustomerApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel ChangeCustomerApprovedStatus(ApproveRejectViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Project project = db.Project.FirstOrDefault(p => p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && p.ProjectId == request.Id);
                if (project != null)
                {
                    project.CustomerApprovedSatus = request.ApprovedStatus;
                    project.CustomerQuoteApproverName = string.Empty;
                    project.CustomerRejectReason = request.RejectReason == null ? string.Empty : request.RejectReason;
                    project.CustomerReceiveDate = DateTime.Now;
                    db.Entry(project).State = EntityState.Modified;

                    #region Manage History Table - Inserting Record

                    var customer = db.Customer.FirstOrDefault(p => p.CustomerId == project.CustomerId);

                    string approvedStatusText = request.ApprovedStatus == (int)ApprovedStatusEnum.Approved ? CommonString.Approved : CommonString.Rejected;
                    ProjectHistory projectHistory = new ProjectHistory()
                    {
                        ProjectHistoryId = Guid.NewGuid(),
                        ProjectId = project.ProjectId,
                        EffectDate = DateTime.Now,
                        Action = approvedStatusText,
                        ChangesMadeBy = customer.CustomerName,
                        Notes = string.Empty,
                    };
                    db.ProjectHistory.Add(projectHistory);

                    #endregion

                    db.SaveChanges();

                    response.Message = $"Project Quote {approvedStatusText} by Customer successfully.";

                }
                else
                {
                    response.Message = "Project Quote needs to be approved before Customer approval or rejection.";
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo ChangeCustomerApprovedStatus - {ex}");

                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                return response;
            }
        }

        public ApiResponseModel LoadProjectTemplate(Guid templateId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ProjectTemplates projectTemplates = db.ProjectTemplates.FirstOrDefault(p => p.Id == templateId);
                if (projectTemplates == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    return response;
                }
                decimal totalMarkupPer = 0;
                //string additionalMarkUp = "";
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == projectTemplates.ProjectId);
                #region Rate Type Checking Display Or Not
                //bool IsShowRateType = false;

                //#region Check if there is a separate UOM configured for the Customer for whom we are creating this project quote.
                ////List<SelectListItem> currentcustomerUnits = (from UOMCV in db.UOMforCustomerAndVendor
                ////                                             join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
                ////                                             where UOMCV.Status == (int)StatusEnum.Active
                ////                                             && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                             && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                ////                                             && UOMCV.CustomerId == project.CustomerId
                ////                                             orderby a.UnitOfMeasureName ascending
                ////                                             select new SelectListItem()
                ////                                             {
                ////                                                 Text = a.UnitOfMeasureName,
                ////                                                 Value = UOMCV.Id.ToString(),
                ////                                             }).ToList();
                //List<SelectListItem> currentcustomerUnits = GetCustomerUnits(project.CustomerId);

                //#endregion
                //#region IF Yes
                //if (currentcustomerUnits != null || currentcustomerUnits.Count > 0)
                //{
                //    //check if Customer ID of the template we selected and the Customer ID for whom we are creating this project quote are same.
                //    if (project.CustomerId == templateProject.CustomerId)
                //    {
                //        // Display the Rate Type
                //        IsShowRateType = true;
                //    }
                //    else
                //    {
                //        //Don't Display the Rate Type
                //        IsShowRateType = false;
                //    }
                //}
                //#endregion
                //#region IF No
                //else
                //{
                //    #region Check if there is a separate UOM configured for the Customer of the template we selected.
                //    //List<SelectListItem> templateCustomerUnits = (from UOMCV in db.UOMforCustomerAndVendor
                //    //                                              join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
                //    //                                              where UOMCV.Status == (int)StatusEnum.Active
                //    //                                              && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //    //                                              && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                //    //                                              && UOMCV.CustomerId == templateProject.CustomerId
                //    //                                              orderby a.UnitOfMeasureName ascending
                //    //                                              select new SelectListItem()
                //    //                                              {
                //    //                                                  Text = a.UnitOfMeasureName,
                //    //                                                  Value = UOMCV.Id.ToString(),
                //    //                                              }).ToList();
                //    List<SelectListItem> templateCustomerUnits = GetCustomerUnits(templateProject.CustomerId);
                //    #endregion
                //    if (templateCustomerUnits != null || templateCustomerUnits.Count > 0)
                //    {
                //        //Don't Display the Rate Type
                //        IsShowRateType = false;
                //    }
                //    else
                //    {
                //        // Display the Rate Type
                //        IsShowRateType = true;
                //    }
                //}
                //#endregion

                bool isSameCustomer = false;
                bool isRateFromMarkUpSameInBoth = false;
                if (templateProject != null)
                {
                    if (project.CustomerId == templateProject.CustomerId)
                    {
                        isSameCustomer = true;
                        if (project.IsRateFromMarkup == templateProject.IsRateFromMarkup)
                        {
                            isRateFromMarkUpSameInBoth = true;
                        }
                    }
                }
                else // Because The Default Current Project Prices Loaded so  
                {
                    isSameCustomer = true;
                    isRateFromMarkUpSameInBoth = true;
                }


                #endregion Rate Type Checking Display Or Not
                ProjectBidItemDetail projectBidItemDetail = db.ProjectBidItemDetail.FirstOrDefault(p => p.ProjectId == projectTemplates.ProjectId && p.BidClassId == projectTemplates.BidClassId && p.BidItemId == projectTemplates.BidItemId);


                int bidItemQty = projectTemplates.BidItemQty;
                ProjectJobItemsViewModel projectJobItems = new ProjectJobItemsViewModel();
                projectJobItems.TaxApplicable = project.TaxApplicable;
                projectJobItems.TaxPercentage = project.TaxPercentage;
                projectJobItems.NetProfitMarkup = projectBidItemDetail.NetProfitMarkup;
                projectJobItems.NetProfitMargin = projectBidItemDetail.NetProfitMargin;
                projectJobItems.CustomerId = project.CustomerId;
                //if (IsShowRateType)
                //{
                #region OLD CODE
                //projectJobItems.ProjectEmployees = (from ped in db.ProjectEmployeeDetail
                //                                    join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                    join usr in db.Users on ped.EmployeeId equals usr.ID
                //                                    join a in db.EmployeeTitle on ped.EmployeeTitleId equals a.EmployeeTitleId into aa
                //                                    from title in aa.DefaultIfEmpty()
                //                                    join b in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals b.Id into bb
                //                                    from uomcv in bb.DefaultIfEmpty()
                //                                    where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                //                                    join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
                //                                    from uom in cc.DefaultIfEmpty()
                //                                    where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                    select new ProjectEmployeeDetailViewModel
                //                                    {
                //                                        Id = ped.Id,
                //                                        ProjectId = ped.ProjectId,
                //                                        EmployeeId = ped.EmployeeId,
                //                                        EmployeeName = usr.FirstName + ' ' + usr.LastName,
                //                                        EmployeeTitleId = ped.EmployeeTitleId,
                //                                        EmployeeTitleName = title.EmployeeTitleName,
                //                                        Hours = ped.Hours,
                //                                        UOMForCustomerAndVendorId = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.UOMForCustomerAndVendorId : null,
                //                                        RateTypeName = isSameCustomer && isRateFromMarkUpSameInBoth == true ? uom.UnitOfMeasureName : null,
                //                                        RawUnitCost = ped.RawUnitCost,
                //                                        TotalCost = ped.TotalCost,
                //                                        UnitPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                //                                        TotalPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                //                                        ExtraMarkupPercentage = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                //                                        AdditionalMarkupPercentage = totalMarkupPer,
                //                                        //AdditionalMarkup = additionalMarkUp,
                //                                        RefId = ped.RefId,
                //                                        IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                        IsTaxApply = ped.IsTaxApply,
                //                                        TaxAmount = ped.TaxAmount
                //                                    }).ToList(); 
                #endregion
                projectJobItems.ProjectEmployees = (from ped in db.ProjectEmployeeDetail
                                                    join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                    join usr in db.Employee on ped.EmployeeId equals usr.ID
                                                    //join a in db.EmployeeTitle on ped.EmployeeTitleId equals a.EmployeeTitleId into aa
                                                    //from title in aa.DefaultIfEmpty()
                                                    join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId into dd
                                                    from ic in dd.DefaultIfEmpty()
                                                    where (ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved || ic == null)
                                                    join ps in db.PerDiemSetting on ped.PerDiemSettingId equals ps.Id into ee
                                                    from ps in ee.DefaultIfEmpty()
                                                    join b in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals b.Id into bb
                                                    from uomcv in bb.DefaultIfEmpty()
                                                    where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                                                    //join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
                                                    //from uom in cc.DefaultIfEmpty()
                                                    where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                    select new ProjectEmployeeDetailViewModel
                                                    {
                                                        Id = ped.Id,
                                                        ProjectId = ped.ProjectId,
                                                        EmployeeId = ped.EmployeeId,
                                                        EmployeeName = usr.FirstName + ' ' + usr.LastName,
                                                        EmployeeTitleId = ped.EmployeeTitleId,
                                                        EmployeeTitleName = ic.ItemDescription != null ? ic.ItemDescription : ps.Name,
                                                        Hours = ped.Hours,
                                                        UOMForCustomerAndVendorId = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.UOMForCustomerAndVendorId : null,
                                                        //RateTypeName = isSameCustomer && isRateFromMarkUpSameInBoth == true ? uomcv.UnitOfMeasureName : null,
                                                        RateTypeName = uomcv.UnitOfMeasureName,
                                                        RawUnitCost = ped.RawUnitCost,
                                                        TotalCost = ped.TotalCost,
                                                        UnitPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                        TotalPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                        ExtraMarkupPercentage = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                        AdditionalMarkupPercentage = totalMarkupPer,
                                                        //AdditionalMarkup = additionalMarkUp,
                                                        RefId = ped.RefId,
                                                        IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                                                        IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                        TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,

                                                        AdditionalCost = ped.AdditionalCost,
                                                        ItemCodeId = ped.ItemCodeId != null ? ped.ItemCodeId : ped.PerDiemSettingId,
                                                        ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                        EmployeeItemName = ic.ItemDescription,
                                                        isPerDiemSetting = ped.PerDiemSettingId == null ? false : true,
                                                        SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                    }).ToList();

                //projectJobItems.ProjectContractEmployees = (from ped in db.ProjectContractEmployeeDetail
                //                                            join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                            join usr in db.Users on ped.EmployeeId equals usr.ID
                //                                            join a in db.EmployeeTitle on ped.EmployeeTitleId equals a.EmployeeTitleId into aa
                //                                            from title in aa.DefaultIfEmpty()
                //                                            join b in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals b.Id into bb
                //                                            from uomcv in bb.DefaultIfEmpty()
                //                                            where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                //                                            join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
                //                                            from uom in cc.DefaultIfEmpty()
                //                                            where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                            select new ProjectContractEmployeeDetailViewModel
                //                                            {
                //                                                Id = ped.Id,
                //                                                ProjectId = ped.ProjectId,
                //                                                EmployeeId = ped.EmployeeId,
                //                                                EmployeeName = usr.FirstName + ' ' + usr.LastName,
                //                                                EmployeeTitleId = ped.EmployeeTitleId,
                //                                                EmployeeTitleName = title.EmployeeTitleName,
                //                                                Hours = ped.Hours,
                //                                                UOMForCustomerAndVendorId = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.UOMForCustomerAndVendorId : null,
                //                                                RateTypeName = isSameCustomer && isRateFromMarkUpSameInBoth == true ? uom.UnitOfMeasureName : null,
                //                                                RawUnitCost = ped.RawUnitCost,
                //                                                TotalCost = ped.TotalCost,
                //                                                UnitPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                //                                                TotalPrice = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                //                                                ExtraMarkupPercentage = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                //                                                AdditionalMarkupPercentage = totalMarkupPer,
                //                                                //AdditionalMarkup = additionalMarkUp,
                //                                                RefId = ped.RefId,
                //                                                IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                            }).ToList();
                //projectJobItems.ProjectFleets = (from ped in db.ProjectFleetDetail
                //                                 join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                 join ast in db.AssignAsset on ped.AssignAssetId equals ast.Id
                //                                 join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //                                 join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
                //                                 join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                //                                 where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                 join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                //                                 join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                //                                 from vm in bb.DefaultIfEmpty()
                //                                 where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                 select new ProjectFleetDetailViewModel
                //                                 {
                //                                     Id = ped.Id,
                //                                     ProjectId = ped.ProjectId,
                //                                     VendorId = ped.VendorId,
                //                                     VendorName = vm.VendorName,
                //                                     UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //                                     AssignAssetId = ped.AssignAssetId,
                //                                     //AssetName = fa != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : po2.PurchaseOrderNo + '-' + maa.AssignAssetNo + '-' + itm.ItemDescription,
                //                                     AssetName = po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
                //                                     Qty = ped.Qty,
                //                                     RateTypeName = uom.UnitOfMeasureName,
                //                                     RawUnitCost = ped.RawUnitCost,
                //                                     TotalCost = ped.TotalCost,
                //                                     UnitPrice = ped.UnitPrice,
                //                                     TotalPrice = ped.TotalPrice,
                //                                     ExtraMarkupPercentage = ped.ExtraMarkupPercentage,
                //                                     AdditionalMarkupPercentage = totalMarkupPer,
                //                                     //AdditionalMarkup = additionalMarkUp,
                //                                     RefId = ped.RefId
                //                                 }).Distinct().ToList();

                projectJobItems.ProjectFleets = (from ped in db.ProjectFleetDetail
                                                 join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                 join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                 join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                 where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                 //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                 join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                 from vm in bb.DefaultIfEmpty()
                                                 join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                 from uomcst in cc.DefaultIfEmpty()
                                                 where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                 //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                 //from cstUOM in dd.DefaultIfEmpty()
                                                 where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                 select new ProjectFleetDetailViewModel
                                                 {
                                                     Id = ped.Id,
                                                     ProjectId = ped.ProjectId,
                                                     VendorId = ped.VendorId,
                                                     VendorName = vm.VendorName,
                                                     ItemCodeId = ped.ItemCodeId,
                                                     ItemDescription = ic.ItemDescription,
                                                     Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                     UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                     RateTypeName = uomcv.UnitOfMeasureName,
                                                     RawUnitCost = ped.RawUnitCost,
                                                     TotalCost = ped.TotalCost,
                                                     UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                     TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                     CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                     ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                     AdditionalMarkupPercentage = totalMarkupPer,
                                                     CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                     IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                                                     AdditionalCost = ped.AdditionalCost,
                                                     VendorQty = ped.VendorQty,
                                                     IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                     TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,

                                                     ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                     SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                 }).ToList();
                projectJobItems.ProjectEquipments = (from ped in db.ProjectEquipmentDetail
                                                     join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                     join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                     join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                     where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                     join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                     from vm in bb.DefaultIfEmpty()
                                                     join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                     from uomcst in cc.DefaultIfEmpty()
                                                     where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                     //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                     //from cstUOM in dd.DefaultIfEmpty()
                                                     where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                     select new ProjectEquipmentDetailViewModel
                                                     {
                                                         Id = ped.Id,
                                                         ProjectId = ped.ProjectId,
                                                         VendorId = ped.VendorId,
                                                         VendorName = vm.VendorName,
                                                         ItemCodeId = ped.ItemCodeId,
                                                         ItemDescription = ic.ItemDescription,
                                                         Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                         UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                         RateTypeName = uomcv.UnitOfMeasureName,
                                                         RawUnitCost = ped.RawUnitCost,
                                                         TotalCost = ped.TotalCost,
                                                         UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                         TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                         CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                         ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                         AdditionalMarkupPercentage = totalMarkupPer,
                                                         CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                         IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM

                                                         AdditionalCost = ped.AdditionalCost,
                                                         VendorQty = ped.VendorQty,
                                                         IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                         TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,

                                                         ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                         SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                     }).ToList();
                projectJobItems.ProjectHauls = (from ped in db.ProjectHaulDetail
                                                join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                from vm in bb.DefaultIfEmpty()
                                                join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                from uomcst in cc.DefaultIfEmpty()
                                                where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                //from cstUOM in dd.DefaultIfEmpty()
                                                where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                select new ProjectHaulDetailViewModel
                                                {
                                                    Id = ped.Id,
                                                    ProjectId = ped.ProjectId,
                                                    VendorId = ped.VendorId,
                                                    VendorName = vm.VendorName,
                                                    ItemCodeId = ped.ItemCodeId,
                                                    ItemDescription = ic.ItemDescription,
                                                    Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                    UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                    RateTypeName = uomcv.UnitOfMeasureName,
                                                    RawUnitCost = ped.RawUnitCost,
                                                    TotalCost = ped.TotalCost,
                                                    UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                    TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                    CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                    ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                    AdditionalMarkupPercentage = totalMarkupPer,
                                                    CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                    IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                                                    AdditionalCost = ped.AdditionalCost,
                                                    VendorQty = ped.VendorQty,
                                                    IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                    TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,

                                                    ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                    SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                }).ToList();
                projectJobItems.ProjectServices = (from ped in db.ProjectServiceDetail
                                                   join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                   join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                   join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                   where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                   //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                   join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                   from vm in bb.DefaultIfEmpty()
                                                   join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                   from uomcst in cc.DefaultIfEmpty()
                                                   where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                   //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                   //from cstUOM in dd.DefaultIfEmpty()
                                                   where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                   select new ProjectServiceDetailViewModel
                                                   {
                                                       Id = ped.Id,
                                                       ProjectId = ped.ProjectId,
                                                       VendorId = ped.VendorId,
                                                       VendorName = vm.VendorName,
                                                       ItemCodeId = ped.ItemCodeId,
                                                       ItemDescription = ic.ItemDescription,
                                                       Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                       UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                       RateTypeName = uomcv.UnitOfMeasureName,
                                                       RawUnitCost = ped.RawUnitCost,
                                                       TotalCost = ped.TotalCost,
                                                       UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                       TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                       CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                       ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                       AdditionalMarkupPercentage = totalMarkupPer,
                                                       CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                       IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                                                       AdditionalCost = ped.AdditionalCost,
                                                       VendorQty = ped.VendorQty,
                                                       IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                       TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,

                                                       ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                       SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                   }).ToList();
                projectJobItems.ProjectMaterials = (from ped in db.ProjectMaterialDetail
                                                    join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                                                    join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                                                    join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                                                    where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                    //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                                                    join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                                                    from vm in bb.DefaultIfEmpty()
                                                    join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id into cc
                                                    from uomcst in cc.DefaultIfEmpty()
                                                    where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                    //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                    //from cstUOM in dd.DefaultIfEmpty()
                                                    where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                    select new ProjectMaterialDetailViewModel
                                                    {
                                                        Id = ped.Id,
                                                        ProjectId = ped.ProjectId,
                                                        VendorId = ped.VendorId,
                                                        VendorName = vm.VendorName,
                                                        ItemCodeId = ped.ItemCodeId,
                                                        ItemDescription = ic.ItemDescription,
                                                        Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.Qty : 0,
                                                        UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                                                        RateTypeName = uomcv.UnitOfMeasureName,
                                                        RawUnitCost = ped.RawUnitCost,
                                                        TotalCost = ped.TotalCost,
                                                        UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.UnitPrice : 0,
                                                        TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.TotalPrice : 0,
                                                        CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.CustomerUOMId : null,
                                                        ExtraMarkupPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? ped.ExtraMarkupPercentage : 0,
                                                        AdditionalMarkupPercentage = totalMarkupPer,
                                                        CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                        IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                                                        AdditionalCost = ped.AdditionalCost,
                                                        VendorQty = ped.VendorQty,
                                                        IsTaxApply = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.IsTaxApply : false,
                                                        TaxAmount = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.TaxAmount : 0,

                                                        ProjectBidItemDetailId = ped.ProjectBidItemDetailId,
                                                        SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? ped.SubTotal : 0,
                                                    }).ToList();

                List<int> AssetEventAndStatusIds = new List<int> { 0, 2, 4, 7, 9, 12 };

                projectJobItems.ProjectFleetAssets = (from p in db.ProjectAssetDetail
                                                      join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                      join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                      from uomcst in cc.DefaultIfEmpty()
                                                      where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                      //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                      //from cstUOM in dd.DefaultIfEmpty()
                                                      join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                      join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                      where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                      from po in bb.DefaultIfEmpty()
                                                      join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                      from ac in aa.DefaultIfEmpty()
                                                      where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                                                      //&& ast.AssetEventAndStatusId == 0
                                                      && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                      && ast.IsDeleted == false
                                                      where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Fleet" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                      select new ProjectAssetDetailViewModel
                                                      {
                                                          Id = p.Id,
                                                          ProjectId = p.ProjectId,
                                                          ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                          TabType = p.TabType,
                                                          AssignAssetId = p.AssignAssetId,
                                                          Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                          RawUnitCost = p.RawUnitCost,
                                                          TotalCost = p.TotalCost,
                                                          CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                          ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                          UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                          TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                          IsRateFromMarkup = project.IsRateFromMarkup,
                                                          CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                          AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,

                                                          AdditionalCost = p.AdditionalCost,
                                                          VendorQty = p.VendorQty,
                                                          IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                          TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                          SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                      }).ToList();

                projectJobItems.ProjectEquipmentAssets = (from p in db.ProjectAssetDetail
                                                          join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                          join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                          from uomcst in cc.DefaultIfEmpty()
                                                          where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                          //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                          //from cstUOM in dd.DefaultIfEmpty()
                                                          join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                          join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                          where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                          join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                          from po in bb.DefaultIfEmpty()
                                                          join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                          from ac in aa.DefaultIfEmpty()
                                                          where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "equipment"
                                                          //&& ast.AssetEventAndStatusId == 0
                                                          && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                          && ast.IsDeleted == false
                                                          where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Equipment" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                          select new ProjectAssetDetailViewModel
                                                          {
                                                              Id = p.Id,
                                                              ProjectId = p.ProjectId,
                                                              ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                              TabType = p.TabType,
                                                              AssignAssetId = p.AssignAssetId,
                                                              Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                              RawUnitCost = p.RawUnitCost,
                                                              TotalCost = p.TotalCost,
                                                              CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                              ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                              UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                              TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                              IsRateFromMarkup = project.IsRateFromMarkup,
                                                              CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                              AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,

                                                              AdditionalCost = p.AdditionalCost,
                                                              VendorQty = p.VendorQty,
                                                              IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                              TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                              SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                          }).ToList();

                projectJobItems.ProjectHaulAssets = (from p in db.ProjectAssetDetail
                                                     join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                     join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                     from uomcst in cc.DefaultIfEmpty()
                                                     where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                     //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                     //from cstUOM in dd.DefaultIfEmpty()
                                                     join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                     join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                     where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                     from po in bb.DefaultIfEmpty()
                                                     join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                     from ac in aa.DefaultIfEmpty()
                                                     where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "haul"
                                                     //&& ast.AssetEventAndStatusId == 0
                                                     && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                     && ast.IsDeleted == false
                                                     where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Haul" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                     select new ProjectAssetDetailViewModel
                                                     {
                                                         Id = p.Id,
                                                         ProjectId = p.ProjectId,
                                                         ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                         TabType = p.TabType,
                                                         AssignAssetId = p.AssignAssetId,
                                                         Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                         RawUnitCost = p.RawUnitCost,
                                                         TotalCost = p.TotalCost,
                                                         CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                         ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                         UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                         TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                         IsRateFromMarkup = project.IsRateFromMarkup,
                                                         CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                         AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,

                                                         AdditionalCost = p.AdditionalCost,
                                                         VendorQty = p.VendorQty,
                                                         IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                         TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                         SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                     }).ToList();


                projectJobItems.ProjectServiceAssets = (from p in db.ProjectAssetDetail
                                                        join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                        join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                        from uomcst in cc.DefaultIfEmpty()
                                                        where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                        //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                        //from cstUOM in dd.DefaultIfEmpty()
                                                        join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                        join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                        where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                        from po in bb.DefaultIfEmpty()
                                                        join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                        from ac in aa.DefaultIfEmpty()
                                                        where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "service"
                                                        //&& ast.AssetEventAndStatusId == 0
                                                        && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                        && ast.IsDeleted == false
                                                        where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Service" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                        select new ProjectAssetDetailViewModel
                                                        {
                                                            Id = p.Id,
                                                            ProjectId = p.ProjectId,
                                                            ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                            TabType = p.TabType,
                                                            AssignAssetId = p.AssignAssetId,
                                                            Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                            RawUnitCost = p.RawUnitCost,
                                                            TotalCost = p.TotalCost,
                                                            CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                            ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                            UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                            TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                            IsRateFromMarkup = project.IsRateFromMarkup,
                                                            CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                            AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,

                                                            AdditionalCost = p.AdditionalCost,
                                                            VendorQty = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.VendorQty : 0,
                                                            IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                            TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                            SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                        }).ToList();

                projectJobItems.ProjectMaterialAssets = (from p in db.ProjectAssetDetail
                                                         join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                                                         join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                                                         from uomcst in cc.DefaultIfEmpty()
                                                         where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                                                         //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                                                         //from cstUOM in dd.DefaultIfEmpty()
                                                         join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                                                         join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                         where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                         join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                                                         from po in bb.DefaultIfEmpty()
                                                         join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                                                         from ac in aa.DefaultIfEmpty()
                                                         where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "material"
                                                         //&& ast.AssetEventAndStatusId == 0
                                                         && AssetEventAndStatusIds.Contains(ast.AssetEventAndStatusId)
                                                         && ast.IsDeleted == false
                                                         where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Material" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                                                         select new ProjectAssetDetailViewModel
                                                         {
                                                             Id = p.Id,
                                                             ProjectId = p.ProjectId,
                                                             ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                                                             TabType = p.TabType,
                                                             AssignAssetId = p.AssignAssetId,
                                                             Qty = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.Qty : 0,
                                                             RawUnitCost = p.RawUnitCost,
                                                             TotalCost = p.TotalCost,
                                                             CustomerUOMId = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.CustomerUOMId : null,
                                                             ExtraMarkUpPercentage = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.ExtraMarkUpPercentage : 0,
                                                             UnitPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.UnitPrice : 0,
                                                             TotalPrice = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TotalPrice : 0,
                                                             IsRateFromMarkup = project.IsRateFromMarkup,
                                                             CustomerUOMName = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? uomcst.UnitOfMeasureName : "",
                                                             AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,

                                                             AdditionalCost = p.AdditionalCost,
                                                             VendorQty = p.VendorQty,
                                                             IsTaxApply = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.IsTaxApply : false,
                                                             TaxAmount = isSameCustomer == true && isRateFromMarkUpSameInBoth == true ? p.TaxAmount : 0,
                                                             SubTotal = isSameCustomer && isRateFromMarkUpSameInBoth == true ? p.SubTotal : 0,
                                                         }).ToList();


                //}
                //else
                //{
                //    projectJobItems.ProjectEmployees = (from ped in db.ProjectEmployeeDetail
                //                                        join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                        join usr in db.Users on ped.EmployeeId equals usr.ID
                //                                        join a in db.EmployeeTitle on ped.EmployeeTitleId equals a.EmployeeTitleId into aa
                //                                        from title in aa.DefaultIfEmpty()
                //                                        join b in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals b.Id into bb
                //                                        from uomcv in bb.DefaultIfEmpty()
                //                                        where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                //                                        join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
                //                                        from uom in cc.DefaultIfEmpty()
                //                                        where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                        select new ProjectEmployeeDetailViewModel
                //                                        {
                //                                            Id = ped.Id,
                //                                            ProjectId = ped.ProjectId,
                //                                            EmployeeId = ped.EmployeeId,
                //                                            EmployeeName = usr.FirstName + ' ' + usr.LastName,
                //                                            EmployeeTitleId = ped.EmployeeTitleId,
                //                                            EmployeeTitleName = title.EmployeeTitleName,
                //                                            Hours = ped.Hours,
                //                                            UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //                                            RateTypeName = uom.UnitOfMeasureName,
                //                                            RawUnitCost = ped.RawUnitCost,
                //                                            TotalCost = ped.TotalCost,
                //                                            UnitPrice = isSameCustomer == true ? ped.UnitPrice : 0,
                //                                            TotalPrice = isSameCustomer == true ? ped.TotalPrice : 0,
                //                                            ExtraMarkupPercentage = isSameCustomer == true ? ped.ExtraMarkupPercentage : 0,
                //                                            AdditionalMarkupPercentage = totalMarkupPer,
                //                                            //AdditionalMarkup = additionalMarkUp,
                //                                            RefId = ped.RefId,
                //                                            IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                        }).ToList();
                //    projectJobItems.ProjectContractEmployees = (from ped in db.ProjectContractEmployeeDetail
                //                                                join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                                join usr in db.Users on ped.EmployeeId equals usr.ID
                //                                                join a in db.EmployeeTitle on ped.EmployeeTitleId equals a.EmployeeTitleId into aa
                //                                                from title in aa.DefaultIfEmpty()
                //                                                join b in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals b.Id into bb
                //                                                from uomcv in bb.DefaultIfEmpty()
                //                                                where (uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcv == null)
                //                                                join c in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals c.UnitOfMeasureId into cc
                //                                                from uom in cc.DefaultIfEmpty()
                //                                                where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                                select new ProjectContractEmployeeDetailViewModel
                //                                                {
                //                                                    Id = ped.Id,
                //                                                    ProjectId = ped.ProjectId,
                //                                                    EmployeeId = ped.EmployeeId,
                //                                                    EmployeeName = usr.FirstName + ' ' + usr.LastName,
                //                                                    EmployeeTitleId = ped.EmployeeTitleId,
                //                                                    EmployeeTitleName = title.EmployeeTitleName,
                //                                                    Hours = ped.Hours,
                //                                                    UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //                                                    RateTypeName = uom.UnitOfMeasureName,
                //                                                    RawUnitCost = ped.RawUnitCost,
                //                                                    TotalCost = ped.TotalCost,
                //                                                    UnitPrice = isSameCustomer == true ? ped.UnitPrice : 0,
                //                                                    TotalPrice = isSameCustomer == true ? ped.TotalPrice : 0,
                //                                                    ExtraMarkupPercentage = isSameCustomer == true ? ped.ExtraMarkupPercentage : 0,
                //                                                    AdditionalMarkupPercentage = totalMarkupPer,
                //                                                    //AdditionalMarkup = additionalMarkUp,
                //                                                    RefId = ped.RefId,
                //                                                    IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                                }).ToList();
                //    projectJobItems.ProjectFleets = (from ped in db.ProjectFleetDetail
                //                                     join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                     join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                //                                     join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                //                                     where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                     join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                //                                     join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                //                                     from vm in bb.DefaultIfEmpty()
                //                                         //join uomcst in db.UOMforCustomerAndVendor on ped.CustomerUOMId equals uomcst.Id
                //                                         //where uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                         //join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId
                //                                     where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                     select new ProjectFleetDetailViewModel
                //                                     {
                //                                         Id = ped.Id,
                //                                         ProjectId = ped.ProjectId,
                //                                         VendorId = ped.VendorId,
                //                                         VendorName = vm.VendorName,
                //                                         ItemCodeId = ped.ItemCodeId,
                //                                         ItemDescription = ic.ItemDescription,
                //                                         Qty = ped.Qty,
                //                                         UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //                                         RateTypeName = uom.UnitOfMeasureName,
                //                                         RawUnitCost = ped.RawUnitCost,
                //                                         TotalCost = ped.TotalCost,
                //                                         UnitPrice = isSameCustomer == true ? ped.UnitPrice : 0,
                //                                         TotalPrice = isSameCustomer == true ? ped.TotalPrice : 0,
                //                                         ExtraMarkupPercentage = isSameCustomer == true ? ped.ExtraMarkupPercentage : 0,
                //                                         CustomerUOMId = isSameCustomer == true ? ped.CustomerUOMId : null,
                //                                         AdditionalMarkupPercentage = totalMarkupPer,
                //                                         IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                         //CustomerUOMName = cstUOM.UnitOfMeasureName
                //                                         //AdditionalMarkup = additionalMarkUp
                //                                     }).ToList();
                //    //projectJobItems.ProjectFleets = (from ped in db.ProjectFleetDetail
                //    //                                 join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //    //                                 join ast in db.AssignAsset on ped.AssignAssetId equals ast.Id
                //    //                                 join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //    //                                 join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
                //    //                                 //join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                //    //                                 //where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //    //                                 //join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                //    //                                 join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                //    //                                 from vm in bb.DefaultIfEmpty()
                //    //                                 where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //    //                                 select new ProjectFleetDetailViewModel
                //    //                                 {
                //    //                                     Id = ped.Id,
                //    //                                     ProjectId = ped.ProjectId,
                //    //                                     VendorId = ped.VendorId,
                //    //                                     VendorName = vm.VendorName,
                //    //                                     // UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //    //                                     AssignAssetId = ped.AssignAssetId,
                //    //                                     //AssetName = fa != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : po2.PurchaseOrderNo + '-' + maa.AssignAssetNo + '-' + itm.ItemDescription,
                //    //                                     AssetName = po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
                //    //                                     Qty = ped.Qty,
                //    //                                     // RateTypeName = uom.UnitOfMeasureName,
                //    //                                     RawUnitCost = ped.RawUnitCost,
                //    //                                     TotalCost = ped.TotalCost,
                //    //                                     UnitPrice = ped.UnitPrice,
                //    //                                     TotalPrice = ped.TotalPrice,
                //    //                                     ExtraMarkupPercentage = ped.ExtraMarkupPercentage,
                //    //                                     AdditionalMarkupPercentage = totalMarkupPer,
                //    //                                     //AdditionalMarkup = additionalMarkUp,
                //    //                                     RefId = ped.RefId
                //    //                                 }).Distinct().ToList();
                //    projectJobItems.ProjectEquipments = (from ped in db.ProjectEquipmentDetail
                //                                         join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                         join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                //                                         join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                //                                         where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                         join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                //                                         join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                //                                         from vm in bb.DefaultIfEmpty()
                //                                         where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                         select new ProjectEquipmentDetailViewModel
                //                                         {
                //                                             Id = ped.Id,
                //                                             ProjectId = ped.ProjectId,
                //                                             VendorId = ped.VendorId,
                //                                             VendorName = vm.VendorName,
                //                                             ItemCodeId = ped.ItemCodeId,
                //                                             ItemDescription = ic.ItemDescription,
                //                                             Qty = ped.Qty,
                //                                             UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //                                             RateTypeName = uom.UnitOfMeasureName,
                //                                             RawUnitCost = ped.RawUnitCost,
                //                                             TotalCost = ped.TotalCost,
                //                                             UnitPrice = isSameCustomer == true ? ped.UnitPrice : 0,
                //                                             TotalPrice = isSameCustomer == true ? ped.TotalPrice : 0,
                //                                             ExtraMarkupPercentage = isSameCustomer == true ? ped.ExtraMarkupPercentage : 0,
                //                                             CustomerUOMId = isSameCustomer == true ? ped.CustomerUOMId : null,
                //                                             AdditionalMarkupPercentage = totalMarkupPer,
                //                                             IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                             //AdditionalMarkup = additionalMarkUp
                //                                         }).ToList();
                //    projectJobItems.ProjectHauls = (from ped in db.ProjectHaulDetail
                //                                    join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                    join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                //                                    join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                //                                    where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                    join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                //                                    join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                //                                    from vm in bb.DefaultIfEmpty()
                //                                    where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                    select new ProjectHaulDetailViewModel
                //                                    {
                //                                        Id = ped.Id,
                //                                        ProjectId = ped.ProjectId,
                //                                        VendorId = ped.VendorId,
                //                                        VendorName = vm.VendorName,
                //                                        ItemCodeId = ped.ItemCodeId,
                //                                        ItemDescription = ic.ItemDescription,
                //                                        Qty = ped.Qty,
                //                                        UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //                                        RateTypeName = uom.UnitOfMeasureName,
                //                                        RawUnitCost = ped.RawUnitCost,
                //                                        TotalCost = ped.TotalCost,
                //                                        UnitPrice = isSameCustomer == true ? ped.UnitPrice : 0,
                //                                        TotalPrice = isSameCustomer == true ? ped.TotalPrice : 0,
                //                                        ExtraMarkupPercentage = isSameCustomer == true ? ped.ExtraMarkupPercentage : 0,
                //                                        CustomerUOMId = isSameCustomer == true ? ped.CustomerUOMId : null,
                //                                        AdditionalMarkupPercentage = totalMarkupPer,
                //                                        IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                        //AdditionalMarkup = additionalMarkUp
                //                                    }).ToList();
                //    projectJobItems.ProjectServices = (from ped in db.ProjectServiceDetail
                //                                       join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                       join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                //                                       join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                //                                       where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                       join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                //                                       join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                //                                       from vm in bb.DefaultIfEmpty()
                //                                       where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                       select new ProjectServiceDetailViewModel
                //                                       {
                //                                           Id = ped.Id,
                //                                           ProjectId = ped.ProjectId,
                //                                           VendorId = ped.VendorId,
                //                                           VendorName = vm.VendorName,
                //                                           ItemCodeId = ped.ItemCodeId,
                //                                           ItemDescription = ic.ItemDescription,
                //                                           Qty = ped.Qty,
                //                                           UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //                                           RateTypeName = uom.UnitOfMeasureName,
                //                                           RawUnitCost = ped.RawUnitCost,
                //                                           TotalCost = ped.TotalCost,
                //                                           UnitPrice = isSameCustomer == true ? ped.UnitPrice : 0,
                //                                           TotalPrice = isSameCustomer == true ? ped.TotalPrice : 0,
                //                                           ExtraMarkupPercentage = isSameCustomer == true ? ped.ExtraMarkupPercentage : 0,
                //                                           CustomerUOMId = isSameCustomer == true ? ped.CustomerUOMId : null,
                //                                           AdditionalMarkupPercentage = totalMarkupPer,
                //                                           IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                           //AdditionalMarkup = additionalMarkUp
                //                                       }).ToList();
                //    projectJobItems.ProjectMaterials = (from ped in db.ProjectMaterialDetail
                //                                        join pbi in db.ProjectBidItemDetail on ped.ProjectBidItemDetailId equals pbi.Id
                //                                        join ic in db.ItemCode on ped.ItemCodeId equals ic.ItemCodeId
                //                                        join uomcv in db.UOMforCustomerAndVendor on ped.UOMForCustomerAndVendorId equals uomcv.Id
                //                                        where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                        join uom in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals uom.UnitOfMeasureId
                //                                        join b in db.VendorMaster on ped.VendorId equals b.Id into bb
                //                                        from vm in bb.DefaultIfEmpty()
                //                                        where ped.ProjectId == projectTemplates.ProjectId && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                        select new ProjectMaterialDetailViewModel
                //                                        {
                //                                            Id = ped.Id,
                //                                            ProjectId = ped.ProjectId,
                //                                            VendorId = ped.VendorId,
                //                                            VendorName = vm.VendorName,
                //                                            ItemCodeId = ped.ItemCodeId,
                //                                            ItemDescription = ic.ItemDescription,
                //                                            Qty = ped.Qty,
                //                                            UOMForCustomerAndVendorId = ped.UOMForCustomerAndVendorId,
                //                                            RateTypeName = uom.UnitOfMeasureName,
                //                                            RawUnitCost = ped.RawUnitCost,
                //                                            TotalCost = ped.TotalCost,
                //                                            UnitPrice = isSameCustomer == true ? ped.UnitPrice : 0,
                //                                            TotalPrice = isSameCustomer == true ? ped.TotalPrice : 0,
                //                                            ExtraMarkupPercentage = isSameCustomer == true ? ped.ExtraMarkupPercentage : 0,
                //                                            CustomerUOMId = isSameCustomer == true ? ped.CustomerUOMId : null,
                //                                            AdditionalMarkupPercentage = totalMarkupPer,
                //                                            IsRateFromMarkup = project.IsRateFromMarkup, // Hide Show Customer UOM
                //                                            //AdditionalMarkup = additionalMarkUp
                //                                        }).ToList();



                //    projectJobItems.ProjectFleetAssets = (from p in db.ProjectAssetDetail
                //                                          join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                //                                          join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                //                                          from uomcst in cc.DefaultIfEmpty()
                //                                          where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                //                                          join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                //                                          from cstUOM in dd.DefaultIfEmpty()
                //                                          join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                //                                          join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //                                          where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                          join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                //                                          from po in bb.DefaultIfEmpty()
                //                                          join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                //                                          from ac in aa.DefaultIfEmpty()
                //                                          where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "fleet"
                //                                          && ast.AssetEventAndStatusId == 0
                //                                          && ast.IsDeleted == false
                //                                          where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Fleet" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                          select new ProjectAssetDetailViewModel
                //                                          {
                //                                              Id = p.Id,
                //                                              ProjectId = p.ProjectId,
                //                                              ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                //                                              TabType = p.TabType,
                //                                              AssignAssetId = p.AssignAssetId,
                //                                              Qty = p.Qty,
                //                                              RawUnitCost = p.RawUnitCost,
                //                                              TotalCost = p.TotalCost,
                //                                              CustomerUOMId = isSameCustomer == true ? p.CustomerUOMId : null,
                //                                              ExtraMarkUpPercentage = isSameCustomer == true ? p.ExtraMarkUpPercentage : 0,
                //                                              UnitPrice = isSameCustomer == true ? p.UnitPrice : 0,
                //                                              TotalPrice = isSameCustomer == true ? p.TotalPrice : 0,
                //                                              IsRateFromMarkup = project.IsRateFromMarkup,
                //                                              //CustomerUOMName = cstUOM.UnitOfMeasureName,
                //                                              AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription,
                //                                          }).ToList();

                //    projectJobItems.ProjectEquipmentAssets = (from p in db.ProjectAssetDetail
                //                                              join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                //                                              join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                //                                              from uomcst in cc.DefaultIfEmpty()
                //                                              where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                //                                              join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                //                                              from cstUOM in dd.DefaultIfEmpty()
                //                                              join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                //                                              join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //                                              where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                              join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                //                                              from po in bb.DefaultIfEmpty()
                //                                              join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                //                                              from ac in aa.DefaultIfEmpty()
                //                                              where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "equipment"
                //                                              && ast.AssetEventAndStatusId == 0
                //                                              && ast.IsDeleted == false
                //                                              where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Equipment" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                              select new ProjectAssetDetailViewModel
                //                                              {
                //                                                  Id = p.Id,
                //                                                  ProjectId = p.ProjectId,
                //                                                  ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                //                                                  TabType = p.TabType,
                //                                                  AssignAssetId = p.AssignAssetId,
                //                                                  Qty = p.Qty,
                //                                                  RawUnitCost = p.RawUnitCost,
                //                                                  TotalCost = p.TotalCost,
                //                                                  CustomerUOMId = isSameCustomer == true ? p.CustomerUOMId : null,
                //                                                  ExtraMarkUpPercentage = isSameCustomer == true ? p.ExtraMarkUpPercentage : 0,
                //                                                  UnitPrice = isSameCustomer == true ? p.UnitPrice : 0,
                //                                                  TotalPrice = isSameCustomer == true ? p.TotalPrice : 0,
                //                                                  IsRateFromMarkup = project.IsRateFromMarkup,
                //                                                  //CustomerUOMName = cstUOM.UnitOfMeasureName,
                //                                                  AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription
                //                                              }).ToList();

                //    projectJobItems.ProjectHaulAssets = (from p in db.ProjectAssetDetail
                //                                         join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                //                                         join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                //                                         from uomcst in cc.DefaultIfEmpty()
                //                                         where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                //                                         join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                //                                         from cstUOM in dd.DefaultIfEmpty()
                //                                         join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                //                                         join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //                                         where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                         join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                //                                         from po in bb.DefaultIfEmpty()
                //                                         join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                //                                         from ac in aa.DefaultIfEmpty()
                //                                         where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "haul"
                //                                         && ast.AssetEventAndStatusId == 0
                //                                         && ast.IsDeleted == false
                //                                         where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Haul" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                         select new ProjectAssetDetailViewModel
                //                                         {
                //                                             Id = p.Id,
                //                                             ProjectId = p.ProjectId,
                //                                             ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                //                                             TabType = p.TabType,
                //                                             AssignAssetId = p.AssignAssetId,
                //                                             Qty = p.Qty,
                //                                             RawUnitCost = p.RawUnitCost,
                //                                             TotalCost = p.TotalCost,
                //                                             CustomerUOMId = isSameCustomer == true ? p.CustomerUOMId : null,
                //                                             ExtraMarkUpPercentage = isSameCustomer == true ? p.ExtraMarkUpPercentage : 0,
                //                                             UnitPrice = isSameCustomer == true ? p.UnitPrice : 0,
                //                                             TotalPrice = isSameCustomer == true ? p.TotalPrice : 0,
                //                                             IsRateFromMarkup = project.IsRateFromMarkup,
                //                                             //CustomerUOMName = cstUOM.UnitOfMeasureName,
                //                                             AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription
                //                                         }).ToList();


                //    projectJobItems.ProjectServiceAssets = (from p in db.ProjectAssetDetail
                //                                            join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                //                                            join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                //                                            from uomcst in cc.DefaultIfEmpty()
                //                                            where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                //                                            join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                //                                            from cstUOM in dd.DefaultIfEmpty()
                //                                            join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                //                                            join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //                                            where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                            join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                //                                            from po in bb.DefaultIfEmpty()
                //                                            join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                //                                            from ac in aa.DefaultIfEmpty()
                //                                            where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "service"
                //                                            && ast.AssetEventAndStatusId == 0
                //                                            && ast.IsDeleted == false
                //                                            where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Service" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                            select new ProjectAssetDetailViewModel
                //                                            {
                //                                                Id = p.Id,
                //                                                ProjectId = p.ProjectId,
                //                                                ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                //                                                TabType = p.TabType,
                //                                                AssignAssetId = p.AssignAssetId,
                //                                                Qty = p.Qty,
                //                                                RawUnitCost = p.RawUnitCost,
                //                                                TotalCost = p.TotalCost,
                //                                                CustomerUOMId = isSameCustomer == true ? p.CustomerUOMId : null,
                //                                                ExtraMarkUpPercentage = isSameCustomer == true ? p.ExtraMarkUpPercentage : 0,
                //                                                UnitPrice = isSameCustomer == true ? p.UnitPrice : 0,
                //                                                TotalPrice = isSameCustomer == true ? p.TotalPrice : 0,
                //                                                IsRateFromMarkup = project.IsRateFromMarkup,
                //                                                //CustomerUOMName = cstUOM.UnitOfMeasureName,
                //                                                AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription
                //                                            }).ToList();

                //    projectJobItems.ProjectMaterialAssets = (from p in db.ProjectAssetDetail
                //                                             join pbi in db.ProjectBidItemDetail on p.ProjectBidItemDetailId equals pbi.Id
                //                                             join uomcst in db.UOMforCustomerAndVendor on p.CustomerUOMId equals uomcst.Id into cc
                //                                             from uomcst in cc.DefaultIfEmpty()
                //                                             where (uomcst.Status == (int)StatusEnum.Active && uomcst.ApprovedStatus == (int)ApprovedStatusEnum.Approved || uomcst == null)
                //                                             join cstUOM in db.UnitOfMeasureMaster on uomcst.UnitOfMeasureId equals cstUOM.UnitOfMeasureId into dd
                //                                             from cstUOM in dd.DefaultIfEmpty()
                //                                             join ast in db.AssignAsset on p.AssignAssetId equals ast.Id
                //                                             join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                //                                             where ic.Status == (int)StatusEnum.Active && ic.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                             join b in db.PurchaseOrder on ast.PurchaseOrderId equals b.PurchaseOrderId into bb
                //                                             from po in bb.DefaultIfEmpty()
                //                                             join a in db.AssetCategory on ast.AssetCategoryId equals a.AssetCategoryId into aa
                //                                             from ac in aa.DefaultIfEmpty()
                //                                             where ac.AssetCategoryName != null && ac.AssetCategoryName.ToLower() == "material"
                //                                             && ast.AssetEventAndStatusId == 0
                //                                             && ast.IsDeleted == false
                //                                             where p.ProjectId == projectTemplates.ProjectId && p.TabType == "Material" && pbi.BidClassId == projectTemplates.BidClassId && pbi.BidItemId == projectTemplates.BidItemId
                //                                             select new ProjectAssetDetailViewModel
                //                                             {
                //                                                 Id = p.Id,
                //                                                 ProjectId = p.ProjectId,
                //                                                 ProjectBidItemDetailId = p.ProjectBidItemDetailId,
                //                                                 TabType = p.TabType,
                //                                                 AssignAssetId = p.AssignAssetId,
                //                                                 Qty = p.Qty,
                //                                                 RawUnitCost = p.RawUnitCost,
                //                                                 TotalCost = p.TotalCost,
                //                                                 CustomerUOMId = isSameCustomer == true ? p.CustomerUOMId : null,
                //                                                 ExtraMarkUpPercentage = isSameCustomer == true ? p.ExtraMarkUpPercentage : 0,
                //                                                 UnitPrice = isSameCustomer == true ? p.UnitPrice : 0,
                //                                                 TotalPrice = isSameCustomer == true ? p.TotalPrice : 0,
                //                                                 IsRateFromMarkup = project.IsRateFromMarkup,
                //                                                 //CustomerUOMName = cstUOM.UnitOfMeasureName,
                //                                                 AssetName = po.PurchaseOrderNo != null ? po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription : ast.AssignAssetNo + '-' + ic.ItemDescription
                //                                             }).ToList();


                //}


                projectJobItems.TemplateProjectId = projectTemplates.ProjectId; //return Template project Id
                projectJobItems.ProjectId = projectId; //Returned current Project Id
                projectJobItems.ProfitMargin = project.ProfitMarginPercentage;
                projectJobItems.OverheadRate = project.OverHeadRatePercentage;
                projectJobItems.TaxRate = project.TaxRatePercentage;
                projectJobItems.BondRate = project.BondRatePercentage;
                projectJobItems.BidClassId = projectTemplates.BidClassId;
                projectJobItems.BidItemId = projectTemplates.BidItemId;
                projectJobItems.BidItemQty = projectTemplates.BidItemQty;
                projectJobItems.IsRateFromMarkup = project.IsRateFromMarkup;
                projectJobItems.ListOfBidClass = (from cst in db.BidClassMaster
                                                  where cst.Status == (int)StatusEnum.Active
                                                  orderby cst.BidClassName
                                                  select new SelectListItem()
                                                  {
                                                      Text = cst.BidClassName,
                                                      Value = cst.BidClassId.ToString(),
                                                  }).ToList();
                projectJobItems.ListOfBidItem = (from cst in db.BidItemMaster
                                                 where cst.Status == (int)StatusEnum.Active
                                                 orderby cst.BidItemName
                                                 select new SelectListItem()
                                                 {
                                                     Text = cst.BidItemName,
                                                     Value = cst.BidItemId.ToString(),
                                                 }).ToList();
                projectJobItems.ListOfSaveAsTemplate = yesNoList;
                projectJobItems.ListOfTemplate = (from cst in db.ProjectTemplates
                                                  orderby cst.TemplateName
                                                  select new SelectListItem()
                                                  {
                                                      Text = cst.TemplateName,
                                                      Value = cst.Id.ToString(),
                                                  }).ToList();
                response.Data = projectJobItems;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo LoadProjectTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Load Project Template failed.";
            }
            return response;
        }

        public ApiResponseModel LoadProjectTaskTemplate(Guid templateId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProjectTaskTemplate projectTaskTemplate = db.ProjectTaskTemplate.FirstOrDefault(p => p.Id == templateId);
                if (projectTaskTemplate == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                    return response;
                }
                List<SelectListItem> yesNoList = new List<SelectListItem>
                {
                    new SelectListItem{ Text="Yes", Value = "Yes" },
                    new SelectListItem{ Text="No", Value = "No" },
                };
                ProjectDetailViewModel projectDetail = new ProjectDetailViewModel
                {
                    TemplateProjectId = projectTaskTemplate.ProjectId,
                    ProjectId = projectId,
                    IsSaveAsDraft = false,
                    ListOfTemplate = (from m in db.ProjectTaskTemplate
                                      orderby m.TemplateName
                                      select new SelectListItem
                                      {
                                          Text = m.TemplateName,
                                          Value = m.Id.ToString()
                                      }).ToList(),
                    ListOfSaveAsTemplate = yesNoList
                };
                db.LoadStoredProc("dbo.SP_DataTable_ProjectBidItemList")
                    .WithSqlParam("ProjectId", projectTaskTemplate.ProjectId)
                   .ExecuteStoredProc((handler) =>
                   {
                       projectDetail.projectBidItemListViewModels = handler.ReadToList<ProjectBidItemListViewModel>().ToList();
                   });

                Project templateProject = db.Project.FirstOrDefault(p => p.ProjectId == projectTaskTemplate.ProjectId);
                Project currentProject = db.Project.FirstOrDefault(p => p.ProjectId == projectId);

                if (templateProject.CustomerId != currentProject.CustomerId)
                {
                    projectDetail.projectBidItemListViewModels.ForEach(p => p.UnitPrice = 0);
                    projectDetail.projectBidItemListViewModels.ForEach(p => p.TotalPrice = 0);
                }
                if (templateProject.IsRateFromMarkup != currentProject.IsRateFromMarkup)
                {
                    projectDetail.projectBidItemListViewModels.ForEach(p => p.UnitPrice = 0);
                    projectDetail.projectBidItemListViewModels.ForEach(p => p.TotalPrice = 0);
                }
                if (projectDetail == null)
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
                else
                {
                    response.Data = projectDetail;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo LoadProjectTaskTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Load Project Task Template failed.";
            }
            return response;
        }

        public ApiResponseModel SendQuoteTemplate(QuoteOptionsViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId);
                if (project != null)
                {
                    if (project.ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{project.ProjectName} is rejected.so can not Send Quote.";
                        return response;
                    }
                    if (project.ApprovedStatus == (int)ApprovedStatusEnum.Pending || project.ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{project.ProjectName} status is {project.ApprovedStatus} but not approved yet.so can not Send Quote.";
                        return response;
                    }
                    Customer customer = db.Customer.FirstOrDefault(p => p.CustomerId == project.CustomerId);

                    string emailAddress = string.Empty;
                    if (string.IsNullOrWhiteSpace(project.Email))
                        emailAddress = customer.Email;
                    else
                        emailAddress = project.Email;
                    if (!string.IsNullOrEmpty(emailAddress))
                    {
                        string body = $"Hello {customer.CustomerName}, Your Project Quotation is Attached below.";

                        string attachmentsFolderPath = Path.Combine(_hostingEnvironment.ContentRootPath, "Resources", "Attachments");
                        if (!Directory.Exists(attachmentsFolderPath))
                            Directory.CreateDirectory(attachmentsFolderPath);
                        string fileName = project.ProjectNumber + '_' + project.ProjectName + ".pdf";
                        string filePath = Path.Combine(attachmentsFolderPath, fileName);
                        using (FileStream imageFile = new FileStream(filePath, FileMode.Create))
                        {
                            imageFile.Write(request.PdfFileBytes, 0, request.PdfFileBytes.Length);
                            imageFile.Flush();
                            imageFile.Close();
                            imageFile.Dispose();
                        }
                        Attachment attachment = new Attachment(filePath);
                        bool IsMailSended = _emailHelper.SendEmail(emailAddress, $"Solo Manager - Quote of {project.ProjectName}", body, "", attachment);
                        if (IsMailSended)
                        {
                            response.Message = "Mail is Sended to Customer's email address successfully.";
                            try
                            {
                                if (System.IO.File.Exists(filePath))
                                    System.IO.File.Delete(filePath);
                            }
                            catch
                            {
                            }
                        }
                        else
                        {
                            response.Code = (int)HttpStatusCode.Forbidden;
                            response.Message = "Mail Sending failed.";
                        }
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = "Customer Email not found.So Can not send Quote.";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo SendQuoteTemplate - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Send Quote Template failed";
            }
            return response;
        }

        public ApiResponseModel GetQuoteDetail(Guid projectId, bool isSubTotalOnly, string currentUserName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    if (project.ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{project.ProjectName} is rejected.";
                        return response;
                    }
                    if (project.ApprovedStatus == (int)ApprovedStatusEnum.Pending || project.ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{project.ProjectName} status is {project.ApprovedStatus} but not approved yet.";
                        return response;
                    }
                    Customer customer = db.Customer.FirstOrDefault(p => p.CustomerId == project.CustomerId);
                    CustomerForeman customerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == project.CustomerForemanId);
                    QuoteFormatViewModel quoteFormatViewModel = new QuoteFormatViewModel
                    {
                        ProjectId = project.ProjectId,
                        ProjectName = project.ProjectName,
                        CustomerName = customer != null ? customer.CustomerName : "",
                        CustomerRelativeName = customerForeman != null ? customerForeman.FirstName + ' ' + customerForeman.LastName : "",
                        CreatedDate = DateTime.Now.ToString("MMM dd,yyyy"),
                        StartingDate = project.StartDate.HasValue ? project.StartDate.Value.ToString("MMM dd,yyyy") : "",
                        From = currentUserName,
                        CustomerReceiveDate = project.UpdatedDate.HasValue ? project.UpdatedDate.Value.ToString("MMM dd,yyyy") : "",
                        Phone = string.IsNullOrWhiteSpace(project.Phone) ? customer.Phone : project.Phone,
                        Email = string.IsNullOrWhiteSpace(project.Email) ? customer.Email : project.Email,
                        AddendumReceived = "None",
                        AcceptedBy = project.ApprovedBy
                    };
                    List<ProjectBidItemListViewModel> projectbidItemDetails = new List<ProjectBidItemListViewModel>();
                    if (isSubTotalOnly)
                    {
                        projectbidItemDetails = (from pbi in db.ProjectBidItemDetail
                                                 join bcm in db.BidClassMaster on pbi.BidClassId equals bcm.BidClassId
                                                 join bim in db.BidItemMaster on pbi.BidItemId equals bim.BidItemId
                                                 where pbi.ProjectId == project.ProjectId
                                                 select new ProjectBidItemListViewModel()
                                                 {
                                                     Id = pbi.Id,
                                                     ProjectId = pbi.ProjectId,
                                                     BidClassId = pbi.BidClassId,
                                                     BidClassNo = bcm.BidClassNo,
                                                     BidClassName = bcm.BidClassName,
                                                     BidItemId = pbi.BidItemId,
                                                     BidItemNo = bim.BidItemNo,
                                                     BidItemName = bim.BidItemName,
                                                     BidItemQty = pbi.BidItemQty,
                                                     RawUnitCost = pbi.RawUnitCost,
                                                     UnitPrice = pbi.UnitPrice,
                                                     TotalPrice = pbi.TotalPrice,
                                                 }).ToList();
                    }
                    else
                    {
                        projectbidItemDetails = (from pbi in db.ProjectBidItemDetail
                                                 join bcm in db.BidClassMaster on pbi.BidClassId equals bcm.BidClassId
                                                 join bim in db.BidItemMaster on pbi.BidItemId equals bim.BidItemId
                                                 where pbi.ProjectId == project.ProjectId
                                                 select new ProjectBidItemListViewModel()
                                                 {
                                                     Id = pbi.Id,
                                                     ProjectId = pbi.ProjectId,
                                                     BidClassId = pbi.BidClassId,
                                                     BidClassNo = bcm.BidClassNo,
                                                     BidClassName = bcm.BidClassName,
                                                     BidItemId = pbi.BidItemId,
                                                     BidItemNo = bim.BidItemNo,
                                                     BidItemName = bim.BidItemName,
                                                     BidItemQty = pbi.BidItemQty,
                                                     RawUnitCost = pbi.RawUnitCost,
                                                     UnitPrice = pbi.UnitPrice,
                                                     TotalPrice = pbi.TotalPrice,
                                                 }).ToList();
                    }
                    List<GetBidClassGroupDetailViewModel> bidClassIds =
                        (from pbi in projectbidItemDetails
                         group pbi by pbi.BidClassId into bidClassIdGroup
                         select new GetBidClassGroupDetailViewModel
                         {
                             BidClassId = bidClassIdGroup.Key,
                             BidClassName = bidClassIdGroup.FirstOrDefault().BidClassName,
                             SubTotal = bidClassIdGroup.Sum(x => x.TotalPrice)
                         }).ToList();
                    BidClassGroupModel bidClassGroupModel;
                    List<BidClassGroupModel> bidClassGroupModels = new List<BidClassGroupModel>();
                    foreach (GetBidClassGroupDetailViewModel item in bidClassIds)
                    {
                        bidClassGroupModel = new BidClassGroupModel();
                        foreach (ProjectBidItemListViewModel pbi in projectbidItemDetails)
                        {
                            if (item.BidClassId == pbi.BidClassId)
                            {
                                bidClassGroupModel.BidItems.Add(pbi);
                            }
                        }
                        bidClassGroupModel.BidClassName = item.BidClassName;
                        bidClassGroupModel.SubTotal = item.SubTotal;
                        bidClassGroupModels.Add(bidClassGroupModel);
                    }
                    quoteFormatViewModel.BidClasses.AddRange(bidClassGroupModels);
                    quoteFormatViewModel.Total = bidClassGroupModels.Sum(p => p.SubTotal);
                    response.Data = quoteFormatViewModel;
                    response.Message = "Get Quote Detail Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetQuoteDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "Get Quote Detail failed";
            }
            return response;
        }


        public ApiResponseModel GetSendQuoteDetail(Guid projectId, string currentUserName)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                GetSendQuoteDetailViewModel projectData = (from p in db.Project
                                                           join cst in db.Customer on p.CustomerId equals cst.CustomerId
                                                           join sm in db.StateMaster on p.StateId equals sm.StateId into aa
                                                           from stm in aa.DefaultIfEmpty()
                                                           join cm in db.CountyMaster on p.CountyId equals cm.CountyId into bb
                                                           from cunty in bb.DefaultIfEmpty()
                                                           join cts in db.CityMaster on p.CityId equals cts.CityId into cc
                                                           from ctymstr in cc.DefaultIfEmpty()
                                                           join d in db.LeaseLocation on p.LeaseLocationId equals d.LeaseLocationId into dd
                                                           from ll in dd.DefaultIfEmpty()
                                                           join e in db.Users on p.CreatedBy equals e.ID into ee
                                                           from crusr in ee.DefaultIfEmpty()
                                                           where p.ProjectId == projectId
                                                           select new GetSendQuoteDetailViewModel
                                                           {
                                                               ProjectId = p.ProjectId,
                                                               IsDefaultTemplate = true,
                                                               ProjectNumber = p.ProjectNumber,
                                                               //QuoteDate = DateTime.Now.ToString("MMM dd,yyyy"),
                                                               StartingDate = p.StartDate.HasValue ? p.StartDate.Value.ToString("MMM dd,yyyy") : "",
                                                               ProjectQuoteName = p.ProjectName,
                                                               ApprovedStatus = p.ApprovedStatus,
                                                               CustomerName = cst.CustomerName,
                                                               From = currentUserName,
                                                               Address = p.SteetAddress,
                                                               StateName = stm.StateName == null ? "" : stm.StateName,
                                                               CountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                                               CityName = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                                               LeaseLocationName = ll.LeaseLocationName == null ? "" : ll.LeaseLocationName,
                                                               ZipCode = p.ZipCode,
                                                               CreatedByName = crusr.FirstName + " " + crusr.LastName,
                                                               CustomerEmail = p.Email,
                                                               CustomerId = p.CustomerId
                                                           }).FirstOrDefault();
                if (projectData != null)
                {
                    if (projectData.ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{projectData.ProjectQuoteName} is rejected.";
                        return response;
                    }
                    if (projectData.ApprovedStatus == (int)ApprovedStatusEnum.Pending || projectData.ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = $"{projectData.ProjectQuoteName} status is {projectData.ApprovedStatus} but not approved yet.";
                        return response;
                    }
                    var customerData = (from p in db.Customer
                                        join sm in db.StateMaster on p.StateId equals sm.StateId into aa
                                        from stm in aa.DefaultIfEmpty()
                                        join cm in db.CountyMaster on p.CountyId equals cm.CountyId into bb
                                        from cunty in bb.DefaultIfEmpty()
                                        join cts in db.CityMaster on p.CityId equals cts.CityId into cc
                                        from ctymstr in cc.DefaultIfEmpty()
                                        where p.CustomerId == projectData.CustomerId
                                        select new CustomerViewModel
                                        {
                                            CustomerName = p.CustomerName,
                                            Email = p.Email,
                                            Address = p.Address,
                                            State = stm.StateName == null ? "" : stm.StateName,
                                            Country = cunty.CountyName == null ? "" : cunty.CountyName,
                                            City = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                            ZipCode = p.ZipCode
                                        }).FirstOrDefault();
                    projectData.CustomerEmail = string.IsNullOrWhiteSpace(projectData.CustomerEmail) ? customerData.Email : projectData.CustomerEmail;
                    projectData.Address = string.IsNullOrWhiteSpace(projectData.Address) ? customerData.Address : projectData.Address;
                    projectData.CityName = string.IsNullOrWhiteSpace(projectData.CityName) ? customerData.City : projectData.CityName;
                    projectData.CountyName = string.IsNullOrWhiteSpace(projectData.CountyName) ? customerData.County : projectData.CountyName;
                    projectData.StateName = string.IsNullOrWhiteSpace(projectData.StateName) ? customerData.State : projectData.StateName;
                    projectData.ZipCode = string.IsNullOrWhiteSpace(projectData.ZipCode) ? customerData.ZipCode : projectData.ZipCode;

                    // Step 1: Query to get BidItems with necessary joins and calculations
                    var bidItems = (from pbi in db.ProjectBidItemDetail
                                    join bcm in db.BidClassMaster on pbi.BidClassId equals bcm.BidClassId
                                    join bim in db.BidItemMaster on pbi.BidItemId equals bim.BidItemId
                                    where pbi.ProjectId == projectData.ProjectId
                                    select new BidItemGroupModel
                                    {
                                        BidClassId = pbi.BidClassId,
                                        BidItem = bim.BidItemNo + "-" + bim.BidItemName,
                                        Qty = pbi.BidItemQty,
                                        UnitPrice = pbi.UnitPrice,
                                        Total = pbi.TotalPrice,
                                        TotalTax = pbi.TotalTax
                                    }).ToList(); // Materialize the results as a list to work with

                    // Step 2: Perform grouping and aggregation on the bidItems list
                    var bidClassGroupViewModel = bidItems
                        .GroupBy(bi => bi.BidClassId)
                        .Select(g => new BidClassGroupViewModel
                        {
                            BidClassId = g.Key,
                            BidClass = db.BidClassMaster
                                        .Where(bcm => bcm.BidClassId == g.Key)
                                        .Select(bcm => bcm.BidClassNo + "-" + bcm.BidClassName)
                                        .FirstOrDefault(),
                            Qty = 1,
                            BidItems = g.ToList(),
                            Total = g.Sum(item => item.Total),
                            SubTotal = g.Sum(item => item.Total), // or other logic for SubTotal
                            Tax = g.Sum(item => item.TotalTax)
                        })
                        .ToList();




                    projectData.BidClasses = bidClassGroupViewModel;
                    projectData.Tax = bidClassGroupViewModel.Sum(p => p.Tax);
                    projectData.SubTotal = bidClassGroupViewModel.Sum(p => p.SubTotal);
                    projectData.Total = projectData.SubTotal + projectData.Tax;
                    response.Data = projectData;
                    response.Message = "GetSendQuoteDetail Success.";
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetSendQuoteDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = "GetSendQuoteDetail failed";
            }
            return response;
        }

        //#region Get UOM for Customer Perticular if Not Found Than all 
        //public List<SelectListItem> GetCustomerUnits(long customerId)
        //{
        //    try
        //    {
        //        List<SelectListItem> customerUnits = (from UOMCV in db.UOMforCustomerAndVendor
        //                                              join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
        //                                              where UOMCV.Status == (int)StatusEnum.Active
        //                                              && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
        //                                              && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
        //                                              && UOMCV.CustomerId == customerId
        //                                              orderby a.UnitOfMeasureName ascending
        //                                              select new SelectListItem()
        //                                              {
        //                                                  Text = a.UnitOfMeasureName,
        //                                                  Value = UOMCV.Id.ToString(),
        //                                              }).ToList();
        //        if (customerUnits != null || customerUnits.Count > 0)
        //        {
        //            return customerUnits;
        //        }
        //        else
        //        {
        //            #region Get All Customer Units
        //            List<SelectListItem> allCustomerUnits = (from UOMCV in db.UOMforCustomerAndVendor
        //                                                     join a in db.UnitOfMeasureMaster on UOMCV.UnitOfMeasureId equals a.UnitOfMeasureId
        //                                                     where UOMCV.Status == (int)StatusEnum.Active
        //                                                      && UOMCV.ApprovedStatus == (int)ApprovedStatusEnum.Approved
        //                                                     && UOMCV.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
        //                                                     && UOMCV.CustomerId == null && UOMCV.VendorId == null
        //                                                     orderby a.UnitOfMeasureName ascending
        //                                                     select new SelectListItem()
        //                                                     {
        //                                                         Text = a.UnitOfMeasureName,
        //                                                         Value = UOMCV.Id.ToString(),
        //                                                     }).ToList();
        //            #endregion

        //            if (allCustomerUnits != null && allCustomerUnits.Count > 0)
        //                return allCustomerUnits;
        //            else
        //                return new List<SelectListItem>();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"JobTicketRepo GetCustomerUnits - {ex}");
        //        return new List<SelectListItem>();
        //    }
        //}

        //#endregion


        #region Get UOM for Customer Perticular Or all
        public List<SelectListItem> GetCustomerUnits(long customerId)
        {
            try
            {
                List<SelectListItem> customerUnits = (from uomcv in db.UOMforCustomerAndVendor
                                                          //join a in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals a.UnitOfMeasureId into aa
                                                          //from uom in aa.DefaultIfEmpty()
                                                      where uomcv.Status == (int)StatusEnum.Active
                                                          && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                          && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                          && (uomcv.CustomerId == customerId || (uomcv.CustomerId == null && uomcv.CustomerId == null))
                                                      orderby uomcv.CreatedDate
                                                      select new SelectListItem()
                                                      {
                                                          Text = uomcv.UnitOfMeasureName,
                                                          Value = uomcv.Id.ToString(),
                                                      }).ToList();

                if (customerUnits != null && customerUnits.Count > 0)
                {
                    return customerUnits;
                }
                else
                {
                    return new List<SelectListItem>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetCustomerUnits - {ex}");
                return new List<SelectListItem>();
            }
        }


        public ApiResponseModel GetCustomerUOM(long customerId, Guid? itemCodeId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId).CustomerPriceSheetId;
                List<SelectListItem> customerUnits = (from cpd in db.CustomerPriceSheetDetail
                                                      join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                                      from uom in aa.DefaultIfEmpty()
                                                      where uom.Status == (int)StatusEnum.Active
                                                      && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                      //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                      && cpd.CustomerPriceSheetId == customerPriceSheetid
                                                      && cpd.IsDeleted == false && cpd.ItemCodeId == itemCodeId
                                                      select new SelectListItem()
                                                      {
                                                          Text = uom.UnitOfMeasureName,
                                                          Value = uom.Id.ToString(),
                                                      }).ToList();
                if (customerUnits != null && customerUnits.Count > 0)
                {
                    response.Data = customerUnits;
                }
                else
                {
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetCustomerUOM - {ex}");
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        public ApiResponseModel GetCustomerUOMForEmployee(long customerId, Guid? itemCodeId, Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                Project project = db.Project.Where(p => p.ProjectId == projectId).FirstOrDefault();
                List<SelectListItem> customerUnits = new List<SelectListItem>();
                if (project.IsRateFromMarkup || project == null)
                {
                    customerUnits = (from uomcv in db.UOMforCustomerAndVendor
                                     where (uomcv.UnitOfMeasureName.ToLower() == "daily" || uomcv.UnitOfMeasureName.ToLower() == "hourly")
                                     && uomcv.Status == (int)StatusEnum.Active
                                     && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                     orderby uomcv.CreatedDate
                                     select new SelectListItem()
                                     {
                                         Text = uomcv.UnitOfMeasureName,
                                         Value = uomcv.Id.ToString(),
                                     }).ToList();
                }
                else
                {
                    var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId).CustomerPriceSheetId;
                    customerUnits = (from cpd in db.CustomerPriceSheetDetail
                                     join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                     from uom in aa.DefaultIfEmpty()
                                     where uom.Status == (int)StatusEnum.Active
                                     && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                     //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                     && cpd.CustomerPriceSheetId == customerPriceSheetid
                                     && cpd.IsDeleted == false && cpd.ItemCodeId == itemCodeId
                                     select new SelectListItem()
                                     {
                                         Text = uom.UnitOfMeasureName,
                                         Value = uom.Id.ToString(),
                                     }).ToList();
                }
                if (customerUnits != null && customerUnits.Count > 0)
                {
                    response.Data = customerUnits;
                }
                else
                {
                    response.Data = new List<SelectListItem>();
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetCustomerUOMForEmployee - {ex}");
                response.Data = new List<SelectListItem>();
                return response;
            }
        }

        #endregion

        #region Get UOM for Vendor Perticular Or all
        public List<SelectListItem> GetVendorUnits(long vendorId)
        {
            try
            {
                List<SelectListItem> vendorUnits = (from uomcv in db.UOMforCustomerAndVendor
                                                        //join a in db.UnitOfMeasureMaster on uomcv.UnitOfMeasureId equals a.UnitOfMeasureId into aa
                                                        //from uom in aa.DefaultIfEmpty()
                                                    where uomcv.Status == (int)StatusEnum.Active
                                                   && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                   && uomcv.PriceListTypeId == (int)UOMPriceListTypeEnum.Vendor
                                                   && (uomcv.VendorId == vendorId || (uomcv.VendorId == null && uomcv.CustomerId == null))
                                                    orderby uomcv.CreatedDate
                                                    select new SelectListItem()
                                                    {
                                                        Text = uomcv.UnitOfMeasureName,
                                                        Value = uomcv.Id.ToString(),
                                                    }).ToList();
                if (vendorUnits != null && vendorUnits.Count > 0)
                {
                    return vendorUnits;
                }
                else
                {
                    return new List<SelectListItem>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetVendorUnits - {ex}");
                return new List<SelectListItem>();
            }
        }

        #endregion

        public ApiResponseModel AddAutomaticFleet(Guid projectId, Guid employeeId, int hours, Guid refId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                //string additionalMarkUp = "";
                decimal totalMarkupPer = 0;
                Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    totalMarkupPer = project.ProfitMarginPercentage + project.TaxRatePercentage + project.OverHeadRatePercentage + project.BondRatePercentage;
                    //additionalMarkUp = $"Profit Margin:{project.ProfitMarginPercentage}% <br/> Tax Rate:{project.TaxRatePercentage}% <br/>  OverHead Rate:{project.OverHeadRatePercentage}% <br/> Bond Rate:{project.BondRatePercentage}% <br/>";
                }
                List<ProjectFleetDetailViewModel> projectFleetDetailViewModels = new List<ProjectFleetDetailViewModel>();
                projectFleetDetailViewModels = (from ufa in db.UserFleetAssetMapping
                                                join ast in db.AssignAsset on ufa.AssignAssetId equals ast.Id
                                                join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                                                join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
                                                where ast.IsDeleted == false
                                                && ufa.UserId == employeeId
                                                select new ProjectFleetDetailViewModel()
                                                {
                                                    AssignAssetId = ufa.AssignAssetId,
                                                    AssetName = po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
                                                    Qty = hours,
                                                    RefId = refId,
                                                    //AdditionalMarkup = additionalMarkUp,
                                                    AdditionalMarkupPercentage = totalMarkupPer
                                                }).ToList();
                if (projectFleetDetailViewModels != null && projectFleetDetailViewModels.Count > 0)
                {
                    projectFleetDetailViewModels.ForEach(p => p.ListOfVendor = (from vm in db.VendorMaster
                                                                                where vm.Status == (int)StatusEnum.Active
                                                                                 && vm.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                orderby vm.VendorName
                                                                                select new SelectListItem()
                                                                                {
                                                                                    Text = vm.VendorName,
                                                                                    Value = vm.Id.ToString(),
                                                                                }).ToList()
                                                            );
                    //projectFleetDetailViewModels.ForEach(p => p.ListOfAsset = (from ufa in db.UserFleetAssetMapping
                    //                                                           join ast in db.AssignAsset on ufa.AssignAssetId equals ast.Id
                    //                                                           join ic in db.ItemCode on ast.ItemCodeId equals ic.ItemCodeId
                    //                                                           join po in db.PurchaseOrder on ast.PurchaseOrderId equals po.PurchaseOrderId
                    //                                                           where ast.IsDeleted == false
                    //                                                           && ufa.UserId == employeeId
                    //                                                           select new SelectListItem()
                    //                                                           {
                    //                                                               Text = po.PurchaseOrderNo + '-' + ast.AssignAssetNo + '-' + ic.ItemDescription,
                    //                                                               Value = ufa.AssignAssetId.ToString()
                    //                                                           }).ToList()
                    //                                                        );
                    if (project != null)
                    {
                        projectFleetDetailViewModels.ForEach(p => p.ListOfRateType = GetCustomerUnits(project.CustomerId));
                    }
                    response.Data = projectFleetDetailViewModels;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo AddAutomaticFleet - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetProjectsCustomerData(long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProjectCustomerDetailsViewModel customerData = (from c in db.Customer
                                                                where c.Status != (int)StatusEnum.Deleted
                                                                && c.CustomerId == customerId
                                                                orderby c.CustomerName
                                                                select new ProjectCustomerDetailsViewModel()
                                                                {
                                                                    CustomerId = c.CustomerId,
                                                                    CustomerName = c.CustomerName,
                                                                    Phone = c.Phone,
                                                                    Email = c.Email.ToLower(),
                                                                    FaxNumber = c.FaxNumber,
                                                                    Address = c.Address,
                                                                    CountyId = c.CountyId ?? 0,
                                                                    CityId = c.CityId ?? 0,//CityId = c.CityId.HasValue? c.CityId.Value:0,
                                                                    StateId = c.StateId ?? 0,// StateId = c.StateId.HasValue?c.StateId.Value:0,
                                                                    ZipCode = c.ZipCode
                                                                }).FirstOrDefault();
                if (customerData != null)
                {
                    customerData.ListOfLeaseLocation = (from r in db.LeaseLocation
                                                        where r.Status == (int)StatusEnum.Active
                                                        && r.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                        && r.CustomerId == customerData.CustomerId
                                                        orderby r.LeaseLocationName ascending
                                                        select new SelectListItem()
                                                        {
                                                            Text = r.LeaseLocationName,
                                                            Value = r.LeaseLocationId.ToString(),
                                                        }).ToList();
                    customerData.ListOfCustomerForeman = (from lm in db.CustomerForeman
                                                          orderby lm.FirstName + ' ' + lm.LastName
                                                          where lm.Status == (int)StatusEnum.Active
                                                           && lm.CustomerId == customerData.CustomerId
                                                          select new SelectListItem
                                                          {
                                                              Text = lm.FirstName + ' ' + lm.LastName,
                                                              Value = lm.CustomerForemanId.ToString(),
                                                          }).ToList();
                    //customerData.ListOfState = (from lm in db.StateMaster
                    //                            orderby lm.StateName
                    //                            select new SelectListItem
                    //                            {
                    //                                Text = lm.StateName,
                    //                                Value = lm.StateId.ToString(),
                    //                            }).ToList();
                    customerData.ListOfCounty = (from cm in db.CountyMaster
                                                 orderby cm.CountyName
                                                 where cm.StateId == customerData.StateId
                                                 select new SelectListItem
                                                 {
                                                     Text = cm.CountyName,
                                                     Value = cm.CountyId.ToString(),
                                                 }).ToList();
                    customerData.ListOfCity = (from ctm in db.CityMaster
                                               orderby ctm.CityName
                                               where ctm.CountyId == customerData.CountyId
                                               select new SelectListItem
                                               {
                                                   Text = ctm.CityName,
                                                   Value = ctm.CityId.ToString(),
                                               }).ToList();
                    response.Data = customerData;
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerRepo GetCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel DeleteJobBid(Guid jobBidId, Guid userId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {

                ProjectBidItemDetail projectBidItemDetail = db.ProjectBidItemDetail.FirstOrDefault(p => p.Id == jobBidId);
                if (projectBidItemDetail != null)
                {
                    Project project = db.Project.FirstOrDefault(p => p.ApprovedStatus != (int)ApprovedStatusEnum.Pending && p.ProjectId == projectBidItemDetail.ProjectId);
                    if (project != null)
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = "Only pending Project's Job Bid deleted!";
                        return response;
                    }

                    using IDbContextTransaction transaction = db.Database.BeginTransaction();
                    try
                    {
                        List<ProjectEquipmentDetail> projectEquipmentDetails = db.ProjectEquipmentDetail.Where(p => p.ProjectBidItemDetailId == projectBidItemDetail.Id).ToList();
                        if (projectEquipmentDetails != null && projectEquipmentDetails.Count > 0)
                        {
                            db.ProjectEquipmentDetail.RemoveRange(projectEquipmentDetails);
                            db.SaveChanges();
                        }
                        List<ProjectHaulDetail> projectHaulDetails = db.ProjectHaulDetail.Where(p => p.ProjectBidItemDetailId == projectBidItemDetail.Id).ToList();
                        if (projectHaulDetails != null && projectHaulDetails.Count > 0)
                        {
                            db.ProjectHaulDetail.RemoveRange(projectHaulDetails);
                            db.SaveChanges();
                        }
                        List<ProjectServiceDetail> projectServiceDetails = db.ProjectServiceDetail.Where(p => p.ProjectBidItemDetailId == projectBidItemDetail.Id).ToList();
                        if (projectServiceDetails != null && projectServiceDetails.Count > 0)
                        {
                            db.ProjectServiceDetail.RemoveRange(projectServiceDetails);
                            db.SaveChanges();
                        }
                        List<ProjectMaterialDetail> projectMaterialDetails = db.ProjectMaterialDetail.Where(p => p.ProjectBidItemDetailId == projectBidItemDetail.Id).ToList();
                        if (projectMaterialDetails != null && projectMaterialDetails.Count > 0)
                        {
                            db.ProjectMaterialDetail.RemoveRange(projectMaterialDetails);
                            db.SaveChanges();
                        }
                        List<ProjectEmployeeDetail> projectEmployeeDetails = db.ProjectEmployeeDetail.Where(p => p.ProjectBidItemDetailId == projectBidItemDetail.Id).ToList();
                        if (projectEmployeeDetails != null && projectEmployeeDetails.Count > 0)
                        {
                            db.ProjectEmployeeDetail.RemoveRange(projectEmployeeDetails);
                            db.SaveChanges();
                        }
                        //List<ProjectContractEmployeeDetail> projectContractEmployeeDetail = db.ProjectContractEmployeeDetail.Where(p => p.ProjectBidItemDetailId == projectBidItemDetail.Id).ToList();
                        //if (projectContractEmployeeDetail != null && projectContractEmployeeDetail.Count > 0)
                        //{
                        //    db.ProjectContractEmployeeDetail.RemoveRange(projectContractEmployeeDetail);
                        //    db.SaveChanges();
                        //}
                        List<ProjectFleetDetail> projectFleetDetail = db.ProjectFleetDetail.Where(p => p.ProjectBidItemDetailId == projectBidItemDetail.Id).ToList();
                        if (projectFleetDetail != null && projectFleetDetail.Count > 0)
                        {
                            db.ProjectFleetDetail.RemoveRange(projectFleetDetail);
                            db.SaveChanges();
                        }

                        #region Delete All Tab Asset
                        List<ProjectAssetDetail> projectAssetDetail = db.ProjectAssetDetail.Where(p => p.ProjectBidItemDetailId == projectBidItemDetail.Id).ToList();
                        if (projectAssetDetail != null && projectAssetDetail.Count > 0)
                        {
                            db.ProjectAssetDetail.RemoveRange(projectAssetDetail);
                            db.SaveChanges();
                        }
                        #endregion

                        #region MyRegion
                        Project updateProject = db.Project.FirstOrDefault(p => p.ProjectId == projectBidItemDetail.ProjectId);
                        if (updateProject != null)
                        {
                            updateProject.TotalRawUnitCost = updateProject.TotalRawUnitCost - (projectBidItemDetail.BidItemQty * projectBidItemDetail.RawUnitCost);
                            updateProject.TotalPriceToCustomer = updateProject.TotalPriceToCustomer - projectBidItemDetail.TotalPrice;
                            updateProject.UpdatedDate = DateTime.Now;
                            updateProject.UpdatedBy = userId;
                            db.SaveChanges();
                        }
                        #endregion

                        db.ProjectBidItemDetail.Remove(projectBidItemDetail);

                        db.SaveChanges();
                        transaction.Commit();

                        response.Message = $"Bid Job {CommonString.DeleteMsg}";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        _logger.LogError($"ProjectRepo DeleteJobBid - {ex}");
                        response.Code = (int)HttpStatusCode.InternalServerError;
                        response.Message = $"Bid Job {CommonString.DeleteFailedMsg}";
                    }
                }
                else
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = CommonString.NoRecordFound;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo DeleteJobBid - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Bid Job {CommonString.DeleteFailedMsg}";
            }
            return response;
        }


        public ApiResponseModel GetRawUnitCostForAsset(Guid assignAssetId, long customerId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                ProjectAssetDetailViewModel model = new ProjectAssetDetailViewModel();
                decimal rawUnitCost = db.AssignAsset.Where(p => p.Id == assignAssetId && p.IsDeleted == false).Select(p => p.Cost).FirstOrDefault();
                Guid itemcodeId = db.AssignAsset.Where(p => p.Id == assignAssetId && p.IsDeleted == false).Select(p => p.ItemCodeId).FirstOrDefault();
                var customerPriceSheetid = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId)?.CustomerPriceSheetId;
                model.ListOfCustomerUOM = (from cpd in db.CustomerPriceSheetDetail
                                           join uom in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uom.Id into aa
                                           from uom in aa.DefaultIfEmpty()
                                           where uom.Status == (int)StatusEnum.Active
                                               && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                               && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                               //&& cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                               && cpd.CustomerPriceSheetId == customerPriceSheetid
                                                && cpd.IsDeleted == false && cpd.ItemCodeId == itemcodeId
                                           select new SelectListItem()
                                           {
                                               Text = uom.UnitOfMeasureName,
                                               Value = uom.Id.ToString(),
                                           }).ToList();

                model.RawUnitCost = rawUnitCost;
                response.Data = model;
                response.Message = "GetRawUnitCostForAsset Success.";

            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetRawUnitCostForAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                response.Data = 0;
            }
            return response;
        }

        public ApiResponseModel GetUnitPriceForAsset(Guid projectId, Guid assignAssetId, Guid customerUOMId, decimal extraMarkup)
        {
            ApiResponseModel response = new ApiResponseModel();
            ProjectQuoteUOMTypeModel pqUOMTypeModel = new ProjectQuoteUOMTypeModel();
            string UOMType = string.Empty;

            try
            {
                if (customerUOMId != Guid.Empty)
                {
                    UOMType = (from uomcv in db.UOMforCustomerAndVendor
                               join uomt in db.UnitOfMeasureTypeMaster on uomcv.MeasureTypeId equals uomt.MeasureTypeId
                               where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved && uomcv.Id == customerUOMId
                               select uomt.MeasureTypeName).FirstOrDefault();
                }

                long customerId = db.Project.FirstOrDefault(p => p.ProjectId == projectId).CustomerId;
                AssignAsset assignAsset = db.AssignAsset.FirstOrDefault(p => p.IsDeleted == false && p.Id == assignAssetId);
                if (assignAsset == null)
                {
                    response.Code = (int)HttpStatusCode.NotFound;
                    response.Message = $"Asset not found.";
                    pqUOMTypeModel.UnitPrice = 0;
                    pqUOMTypeModel.UOMType = UOMType;
                    response.Data = pqUOMTypeModel;
                    return response;
                }
                ItemCode itemCode = db.ItemCode.FirstOrDefault(p => p.ItemCodeId == assignAsset.ItemCodeId && p.Status == (int)StatusEnum.Active && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved);
                if (itemCode != null)
                {
                    Project project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                    if (project == null)
                    {
                        response.Code = (int)HttpStatusCode.NotFound;
                        response.Message = $"No Project found.";
                        pqUOMTypeModel.UnitPrice = 0;
                        pqUOMTypeModel.UOMType = UOMType;
                        response.Data = pqUOMTypeModel;
                        return response;
                    }

                    if (project.IsRateFromMarkup)   // Is MarkUp Selected
                    {
                        decimal rawUnitCost = assignAsset.Cost;
                        decimal unitprice = rawUnitCost * project.ProfitMarginPercentage / 100;
                        unitprice += rawUnitCost * project.TaxRatePercentage / 100;
                        unitprice += rawUnitCost * project.OverHeadRatePercentage / 100;
                        unitprice += rawUnitCost * project.BondRatePercentage / 100;

                        if (extraMarkup > 0)
                        {
                            decimal beforeExtraMarkupUnitPrice = rawUnitCost + unitprice;
                            decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                            pqUOMTypeModel.UnitPrice = beforeExtraMarkupUnitPrice + afterExtraMarkupUnitPrice;
                            pqUOMTypeModel.UOMType = UOMType;
                            response.Data = pqUOMTypeModel;
                        }
                        else
                        {
                            pqUOMTypeModel.UnitPrice = rawUnitCost + unitprice;
                            pqUOMTypeModel.UOMType = UOMType;
                            response.Data = pqUOMTypeModel;
                        }
                    }
                    else
                    {
                        if (itemCode.IsCustomerRate)  // Is Customer PriceSheet Selected
                        {
                            CustomerPriceSheet customerPriceSheet = db.CustomerPriceSheet.FirstOrDefault(p => p.Status == (int)StatusEnum.Active && p.CustomerId == customerId);
                            if (customerPriceSheet == null)
                            {
                                pqUOMTypeModel.UnitPrice = 0;
                                pqUOMTypeModel.UOMType = UOMType;
                                response.Data = pqUOMTypeModel;
                            }
                            else
                            {
                                decimal unitPrice = (from cpd in db.CustomerPriceSheetDetail
                                                     join uomcv in db.UOMforCustomerAndVendor on cpd.UOMForCustomerAndVendorId equals uomcv.Id
                                                     where uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     where cpd.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                     && cpd.CustomerPriceSheetId == customerPriceSheet.CustomerPriceSheetId
                                                     && cpd.UOMForCustomerAndVendorId == customerUOMId && cpd.ItemCodeId == assignAsset.ItemCodeId
                                                     select
                                                         cpd.Price
                                                               ).FirstOrDefault();
                                if (extraMarkup > 0)
                                {
                                    decimal beforeExtraMarkupUnitPrice = unitPrice;
                                    decimal afterExtraMarkupUnitPrice = beforeExtraMarkupUnitPrice * extraMarkup / 100;
                                    pqUOMTypeModel.UnitPrice = unitPrice + afterExtraMarkupUnitPrice;
                                    pqUOMTypeModel.UOMType = UOMType;
                                    response.Data = pqUOMTypeModel;
                                }
                                else
                                {
                                    pqUOMTypeModel.UnitPrice = unitPrice;
                                    pqUOMTypeModel.UOMType = UOMType;
                                    response.Data = pqUOMTypeModel;
                                }
                            }
                        }
                        else
                        {
                            pqUOMTypeModel.UnitPrice = 0;
                            pqUOMTypeModel.UOMType = UOMType;
                            response.Data = pqUOMTypeModel;
                        }
                    }
                }
                else
                {
                    pqUOMTypeModel.UnitPrice = 0;
                    pqUOMTypeModel.UOMType = UOMType;
                    response.Data = pqUOMTypeModel;
                }
                response.Message = $"Get UnitPrice For Asset success.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetUnitPriceForAsset - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Get UnitPrice For Asset failed.";
                pqUOMTypeModel.UnitPrice = 0;
                pqUOMTypeModel.UOMType = UOMType;
                response.Data = pqUOMTypeModel;
            }
            return response;
        }

        public ApiResponseModel GetCustomerData(long customerId, Guid jobClassTypeId, Guid leaseLocationId, long branchLocationId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var customer = (from cst in db.Customer
                                where cst.Status == (int)StatusEnum.Active && cst.CustomerId == customerId
                                select cst).FirstOrDefault();
                if (customer == null)
                {
                    response.Message = "Customer not found or not active";
                    response.Code = (int)HttpStatusCode.NotFound;
                    return response;
                }
                decimal taxPercentage = 0;
                CustomerDataViewModel customerData;
                if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation || customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation || customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
                {
                    taxPercentage = GetTaxPercentage(customerId, jobClassTypeId, leaseLocationId, branchLocationId);
                    customerData = new CustomerDataViewModel()
                    {
                        IsCustomTax = false,
                        CustomTaxName = string.Empty,
                        CustomerSalesTaxTypeId = customer.CustomerSalesTaxTypeId,
                        TaxPercentage = taxPercentage,
                    };
                }
                else if (customer.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                {
                    customerData = (from cst in db.Customer
                                    join a in db.CustomTaxRatesMaster on cst.CustomTaxRatesId equals a.Id into aa
                                    from cstmtx in aa.DefaultIfEmpty()
                                    where cst.Status == (int)StatusEnum.Active && cst.CustomerId == customerId
                                    select new CustomerDataViewModel
                                    {
                                        IsCustomTax = cst.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax, //IsCustomTax = cst.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax ? true : false,
                                        CustomTaxName = cstmtx.CustomTaxName,
                                        CustomerSalesTaxTypeId = cst.CustomerSalesTaxTypeId,
                                        TaxPercentage = cstmtx.TaxPercentage,
                                        CustomTaxId = cstmtx.Id,
                                    }).FirstOrDefault();
                }
                else
                {
                    customerData = new CustomerDataViewModel()
                    {
                        IsCustomTax = false,
                        CustomTaxName = string.Empty,
                        CustomerSalesTaxTypeId = customer.CustomerSalesTaxTypeId,
                        TaxPercentage = 0,
                    };
                }
                response.Data = customerData;

            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetCustomerData - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetEmployeeTitleUnitAndPrice(Guid perDiemId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                PerDiemSettingViewModel perDiemSettingViewModel = (from a in db.PerDiemSetting
                                                                   where a.Status != (int)StatusEnum.Deleted
                                                                   && a.Id == perDiemId
                                                                   select new PerDiemSettingViewModel()
                                                                   {
                                                                       Id = a.Id,
                                                                       Name = a.Name,
                                                                       CreatedDate = a.CreatedDate,
                                                                       CreatedBy = a.CreatedBy,
                                                                       Status = a.Status,
                                                                       Billable = a.Billable,
                                                                       BillableRate = a.BillableRate,
                                                                       CustomerId = a.CustomerId,
                                                                       PayDiemRate = a.PayDiemRate,
                                                                       UOMId = a.UOMId,
                                                                       UpdatedBy = a.Updatedby,
                                                                       UpdatedDate = a.Updateddate,
                                                                   }).FirstOrDefault();
                perDiemSettingViewModel.ListOfCustomer = (from uom in db.UOMforCustomerAndVendor
                                                          where uom.Status == (int)StatusEnum.Active
                                                          && uom.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                          && uom.PriceListTypeId == (int)UOMPriceListTypeEnum.Customer
                                                          && uom.Id == perDiemSettingViewModel.UOMId
                                                          select new SelectListItem()
                                                          {
                                                              Text = uom.UnitOfMeasureName,
                                                              Value = uom.Id.ToString(),
                                                          }).ToList();

                response.Data = perDiemSettingViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetEmployeeTitleUnitAndPrice - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
            }
            return response;
        }


        public ApiResponseModel ViewHistoryDetail(Guid historyId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                DateTime? effectDate = db.ProjectHistory.FirstOrDefault(p => p.ProjectHistoryId == historyId).EffectDate;
                HistoryDetailListViewModel historyDetailListViewModel = new HistoryDetailListViewModel();
                List<Project_Audit> project_Audit = db.Project_Audit.Where(p => p.UpdatedDate == effectDate).Take(2).ToList();
                if (project_Audit != null && project_Audit.Count > 0)
                {
                    Project_Audit oldHistory = project_Audit.Where(p => p.Flag == "OLD").FirstOrDefault();
                    Project_Audit newHistory = project_Audit.Where(p => p.Flag == "NEW").FirstOrDefault();

                    HistoryDetailViewModel historyDetail;
                    if (oldHistory.ProjectName != newHistory.ProjectName)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Project Name";
                        historyDetail.OldValue = oldHistory.ProjectName;
                        historyDetail.NewValue = newHistory.ProjectName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.ProjectNumber != newHistory.ProjectNumber)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Project Number";
                        historyDetail.OldValue = oldHistory.ProjectNumber;
                        historyDetail.NewValue = newHistory.ProjectNumber;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.CustomerId != newHistory.CustomerId)
                    {
                        Customer oldCustomer = db.Customer.FirstOrDefault(p => p.CustomerId == oldHistory.CustomerId);
                        Customer newCustomer = db.Customer.FirstOrDefault(p => p.CustomerId == newHistory.CustomerId);
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Customer";
                        historyDetail.OldValue = oldCustomer.CustomerName;
                        historyDetail.NewValue = newCustomer.CustomerName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                        if (oldCustomer != newCustomer)
                        {
                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Email";
                            historyDetail.OldValue = oldCustomer.Email;
                            historyDetail.NewValue = newCustomer.Email;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Phone";
                            historyDetail.OldValue = oldCustomer.Phone;
                            historyDetail.NewValue = newCustomer.Phone;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Fax";
                            historyDetail.OldValue = oldCustomer.FaxNumber;
                            historyDetail.NewValue = newCustomer.FaxNumber;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Street Address";
                            historyDetail.OldValue = oldCustomer.Address;
                            historyDetail.NewValue = newCustomer.Address;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            string oldStateName = db.StateMaster.FirstOrDefault(p => p.StateId == oldCustomer.StateId).StateName;
                            string newStateName = db.StateMaster.FirstOrDefault(p => p.StateId == newCustomer.StateId).StateName;
                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "State";
                            historyDetail.OldValue = oldStateName;
                            historyDetail.NewValue = newStateName;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            string oldCountyName = db.CountyMaster.FirstOrDefault(p => p.CountyId == oldCustomer.CountyId).CountyName;
                            string newCountyName = db.CountyMaster.FirstOrDefault(p => p.CountyId == newCustomer.CountyId).CountyName;
                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "County";
                            historyDetail.OldValue = oldCountyName;
                            historyDetail.NewValue = newCountyName;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            string oldCityName = db.CityMaster.FirstOrDefault(p => p.CityId == oldCustomer.CityId).CityName;
                            string newCityName = db.CityMaster.FirstOrDefault(p => p.CityId == newCustomer.CityId).CityName;
                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "City";
                            historyDetail.OldValue = oldCityName;
                            historyDetail.NewValue = newCityName;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Zip";
                            historyDetail.OldValue = oldCustomer.ZipCode;
                            historyDetail.NewValue = newCustomer.ZipCode;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                        }
                    }
                    if (oldHistory.LeaseLocationId != newHistory.LeaseLocationId)
                    {
                        string oldLeaseLocationName = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == oldHistory.LeaseLocationId)?.LeaseLocationName;
                        string newLeaseLocationName = db.LeaseLocation.FirstOrDefault(p => p.LeaseLocationId == newHistory.LeaseLocationId)?.LeaseLocationName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Lease Location";
                        historyDetail.OldValue = oldLeaseLocationName;
                        historyDetail.NewValue = newLeaseLocationName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.AepartmentNoOrSiteNo != newHistory.AepartmentNoOrSiteNo)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Apt / Suite#";
                        historyDetail.OldValue = oldHistory.AepartmentNoOrSiteNo;
                        historyDetail.NewValue = newHistory.AepartmentNoOrSiteNo;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.BranchLocationId != newHistory.BranchLocationId)
                    {
                        string oldBranchLocationName = db.BranchLocation.FirstOrDefault(p => p.BranchId == oldHistory.BranchLocationId)?.BranchLocationName;
                        string newBranchLocationName = db.BranchLocation.FirstOrDefault(p => p.BranchId == newHistory.BranchLocationId)?.BranchLocationName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Branch Location";
                        historyDetail.OldValue = oldBranchLocationName;
                        historyDetail.NewValue = newBranchLocationName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.JobClassTypeId != newHistory.JobClassTypeId)
                    {
                        string oldJobClassTypeName = db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == oldHistory.JobClassTypeId)?.JobClassTypeName;
                        string newJobClassTypeName = db.JobClassType.FirstOrDefault(p => p.JobClassTypeId == newHistory.JobClassTypeId)?.JobClassTypeName;
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Job Type";
                        historyDetail.OldValue = oldJobClassTypeName;
                        historyDetail.NewValue = newJobClassTypeName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.CustomerSalesTaxTypeId != newHistory.CustomerSalesTaxTypeId)
                    {
                        string oldCustomerSalesTaxType = "";
                        string newCustomerSalesTaxType = "";
                        if (oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
                            oldCustomerSalesTaxType = "Customer Location";
                        else if (oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
                            oldCustomerSalesTaxType = "Customer Lease Location";
                        else if (oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
                            oldCustomerSalesTaxType = "Branch Location";
                        else if (oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                            oldCustomerSalesTaxType = "Custom Tax";

                        if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLocation)
                            newCustomerSalesTaxType = "Customer Location";
                        else if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomerLeaseLocation)
                            newCustomerSalesTaxType = "Customer Lease Location";
                        else if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.BranchLocation)
                            newCustomerSalesTaxType = "Branch Location";
                        else if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                            newCustomerSalesTaxType = "Custom Tax";

                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Customer Sales Tax Type";
                        historyDetail.OldValue = oldCustomerSalesTaxType;
                        historyDetail.NewValue = newCustomerSalesTaxType;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                        if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax || oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                        {
                            string oldCustomTaxName = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == oldHistory.CustomTaxRatesId)?.CustomTaxName;
                            string newCustomTaxName = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == newHistory.CustomTaxRatesId)?.CustomTaxName;
                            if (oldCustomTaxName != newCustomTaxName)
                            {
                                historyDetail = new HistoryDetailViewModel();
                                historyDetail.ColumnName = "Custom Tax Name";
                                historyDetail.OldValue = string.IsNullOrEmpty(oldCustomTaxName) ? "" : oldCustomTaxName;
                                historyDetail.NewValue = string.IsNullOrEmpty(newCustomTaxName) ? "" : newCustomTaxName;
                                historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                            }
                        }
                    }
                    if (newHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax && oldHistory.CustomerSalesTaxTypeId == (int)CustomerSalesTaxTypeEnum.CustomTax)
                    {
                        string oldCustomTaxName = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == oldHistory.CustomTaxRatesId)?.CustomTaxName;
                        string newCustomTaxName = db.CustomTaxRatesMaster.FirstOrDefault(p => p.Id == newHistory.CustomTaxRatesId)?.CustomTaxName;
                        if (oldCustomTaxName != newCustomTaxName)
                        {
                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Custom Tax Name";
                            historyDetail.OldValue = string.IsNullOrEmpty(oldCustomTaxName) ? "" : oldCustomTaxName;
                            historyDetail.NewValue = string.IsNullOrEmpty(newCustomTaxName) ? "" : newCustomTaxName;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                        }
                    }
                    if (oldHistory.TaxPercentage != newHistory.TaxPercentage)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Tax Percentage";
                        historyDetail.OldValue = oldHistory.TaxPercentage.ToString("N2");
                        historyDetail.NewValue = newHistory.TaxPercentage.ToString("N2");
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.CustomerForemanId != newHistory.CustomerForemanId)
                    {
                        CustomerForeman oldCustomerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == oldHistory.CustomerForemanId);
                        CustomerForeman newCustomerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == newHistory.CustomerForemanId);
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Customer Representative";
                        historyDetail.OldValue = oldCustomerForeman.FirstName + ' ' + oldCustomerForeman.LastName;
                        historyDetail.NewValue = newCustomerForeman.FirstName + ' ' + newCustomerForeman.LastName;
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                        if (oldCustomerForeman != newCustomerForeman)
                        {
                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Contact Fax Number";
                            historyDetail.OldValue = oldCustomerForeman.FaxNumber;
                            historyDetail.NewValue = newCustomerForeman.FaxNumber;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Contact Phone Number";
                            historyDetail.OldValue = oldCustomerForeman.Phone;
                            historyDetail.NewValue = newCustomerForeman.Phone;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);

                            historyDetail = new HistoryDetailViewModel();
                            historyDetail.ColumnName = "Contact Email";
                            historyDetail.OldValue = oldCustomerForeman.Email;
                            historyDetail.NewValue = newCustomerForeman.Email;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                        }
                    }

                    if (oldHistory.IsRateFromMarkup != newHistory.IsRateFromMarkup)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "How you want to rate for this quote?";
                        historyDetail.OldValue = oldHistory.IsRateFromMarkup == true ? "Markup" : "Customer Price Sheet";
                        historyDetail.NewValue = newHistory.IsRateFromMarkup == true ? "Markup" : "Customer Price Sheet";
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }

                    if (oldHistory.StartDate != newHistory.StartDate)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "StartDate";
                        historyDetail.OldValue = oldHistory.StartDate.HasValue ? oldHistory.StartDate.Value.ToString("MM/dd/yyyy") : "";
                        historyDetail.NewValue = newHistory.StartDate.HasValue ? newHistory.StartDate.Value.ToString("MM/dd/yyyy") : "";
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.TargetCompleteDate != newHistory.TargetCompleteDate)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Target Complete Date";
                        historyDetail.OldValue = oldHistory.TargetCompleteDate.HasValue ? oldHistory.TargetCompleteDate.Value.ToString("MM/dd/yyyy") : "";
                        historyDetail.NewValue = newHistory.TargetCompleteDate.HasValue ? newHistory.TargetCompleteDate.Value.ToString("MM/dd/yyyy") : "";
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.ProfitMarginPercentage != newHistory.ProfitMarginPercentage)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Profit Margin ( % )";
                        historyDetail.OldValue = Convert.ToString(oldHistory.ProfitMarginPercentage);
                        historyDetail.NewValue = Convert.ToString(newHistory.ProfitMarginPercentage);
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.TaxRatePercentage != newHistory.TaxRatePercentage)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Tax Rate ( % )";
                        historyDetail.OldValue = Convert.ToString(oldHistory.TaxRatePercentage);
                        historyDetail.NewValue = Convert.ToString(newHistory.TaxRatePercentage);
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.OverHeadRatePercentage != newHistory.OverHeadRatePercentage)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Overhead Rate ( % )";
                        historyDetail.OldValue = Convert.ToString(oldHistory.OverHeadRatePercentage);
                        historyDetail.NewValue = Convert.ToString(newHistory.OverHeadRatePercentage);
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }
                    if (oldHistory.BondRatePercentage != newHistory.BondRatePercentage)
                    {
                        historyDetail = new HistoryDetailViewModel();
                        historyDetail.ColumnName = "Bond Rate ( % )";
                        historyDetail.OldValue = Convert.ToString(oldHistory.BondRatePercentage);
                        historyDetail.NewValue = Convert.ToString(newHistory.BondRatePercentage);
                        historyDetailListViewModel.HistoryDetails.Add(historyDetail);
                    }

                    List<ProjectSupervisorMapping_Audit> auditProjectSupervisorMappingList = new List<ProjectSupervisorMapping_Audit>();
                    List<ProjectEmployeeMapping_Audit> auditProjectEmployeeMappingList = new List<ProjectEmployeeMapping_Audit>();
                    db.LoadStoredProc("dbo.SP_GetProjectHistoryDetail")
                    .WithSqlParam("@historyId", historyId)
                    .ExecuteStoredProc((handler) =>
                    {
                        auditProjectSupervisorMappingList = handler.ReadToList<ProjectSupervisorMapping_Audit>().ToList();
                        handler.NextResult();
                        auditProjectEmployeeMappingList = handler.ReadToList<ProjectEmployeeMapping_Audit>().ToList();
                    });

                    if (auditProjectSupervisorMappingList != null && auditProjectSupervisorMappingList.Count > 0)
                    {
                        var auditProjectSupervisorGroupList = from element in auditProjectSupervisorMappingList
                                                              group element by element.SupervisorId
                                                           into groups
                                                              select groups.OrderByDescending(p => p.UpdatedDate).ToList();
                        string oldSupervisorValue = "", newSupervisorValue = "";
                        foreach (var item in auditProjectSupervisorGroupList)
                        {
                            ProjectSupervisorMapping_Audit newSupervisorHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
                            ProjectSupervisorMapping_Audit oldSupervisorHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
                            if (oldSupervisorHistory == null && newSupervisorHistory != null)
                            {
                                Employee newEmployee = db.Employee.FirstOrDefault(p => p.ID == newSupervisorHistory.SupervisorId);
                                newSupervisorValue += newEmployee.FirstName + ' ' + newEmployee.LastName + ",";
                            }
                            else if (oldSupervisorHistory != null && newSupervisorHistory == null)
                            {
                                Employee oldEmployee = db.Employee.FirstOrDefault(p => p.ID == oldSupervisorHistory.SupervisorId);
                                oldSupervisorValue += oldEmployee.FirstName + ' ' + oldEmployee.LastName + ",";
                            }
                            else if (oldSupervisorHistory != null && newSupervisorHistory != null)
                            {
                                Employee newEmployee = db.Employee.FirstOrDefault(p => p.ID == newSupervisorHistory.SupervisorId);
                                Employee oldEmployee = db.Employee.FirstOrDefault(p => p.ID == oldSupervisorHistory.SupervisorId);
                                newSupervisorValue += newEmployee.FirstName + ' ' + newEmployee.LastName + ",";
                                oldSupervisorValue += oldEmployee.FirstName + ' ' + oldEmployee.LastName + ",";
                            }
                        }
                        if (oldSupervisorValue != newSupervisorValue)
                        {
                            HistoryDetailViewModel historyDetailAssignTo = new HistoryDetailViewModel();
                            historyDetailAssignTo.ColumnName = "Project Admin ( Supervisor ) <img src='/images/modified.png' class='img-fluid' style='height: 21px;'>";
                            newSupervisorValue = newSupervisorValue.Remove(newSupervisorValue.Length - 1, 1);
                            historyDetailAssignTo.NewValue = newSupervisorValue;
                            oldSupervisorValue = oldSupervisorValue.Remove(oldSupervisorValue.Length - 1, 1);
                            historyDetailAssignTo.OldValue = oldSupervisorValue;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailAssignTo);
                        }
                    }

                    if (auditProjectEmployeeMappingList != null && auditProjectEmployeeMappingList.Count > 0)
                    {
                        var auditProjectEmployeeGroupList = from element in auditProjectEmployeeMappingList
                                                            group element by element.EmployeeId
                                                              into groups
                                                            select groups.OrderByDescending(p => p.UpdatedDate).ToList();
                        string OldTitlename = "", newTitleName = "";
                        List<TitleAndNameDisplayModel> titleAndNameDisplayModels = new List<TitleAndNameDisplayModel>();
                        foreach (var item in auditProjectEmployeeGroupList)
                        {
                            ProjectEmployeeMapping_Audit newEmployeeMappingHistory = item.Where(p => p.Flag == "NEW").FirstOrDefault();
                            ProjectEmployeeMapping_Audit oldEmployeeMappingHistory = item.Where(p => p.Flag == "OLD").FirstOrDefault();
                            if (oldEmployeeMappingHistory == null && newEmployeeMappingHistory != null)
                            {
                                Employee newEmployee = db.Employee.FirstOrDefault(p => p.ID == newEmployeeMappingHistory.EmployeeId);
                                newTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == newEmployee.EmployeeTitleId).EmployeeTitleName;
                                string newIsUsedDisplay = newEmployeeMappingHistory.IsUsed == true ? "Yes" : "No";
                                titleAndNameDisplayModels.Add(new TitleAndNameDisplayModel { Flag = "NEW", EmployeeTitleName = newTitleName, EmployeeUsedName = newEmployee.FirstName + ' ' + newEmployee.LastName + " | " + "Is Used: " + newIsUsedDisplay });
                            }
                            else if (oldEmployeeMappingHistory != null && newEmployeeMappingHistory == null)
                            {
                                Employee oldEmployee = db.Employee.FirstOrDefault(p => p.ID == oldEmployeeMappingHistory.EmployeeId);
                                OldTitlename = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == oldEmployee.EmployeeTitleId).EmployeeTitleName;
                                string oldIsUsedDisplay = oldEmployeeMappingHistory.IsUsed == true ? "Yes" : "No";
                                titleAndNameDisplayModels.Add(new TitleAndNameDisplayModel { Flag = "OLD", EmployeeTitleName = OldTitlename, EmployeeUsedName = oldEmployee.FirstName + ' ' + oldEmployee.LastName + " | " + "Is Used: " + oldIsUsedDisplay });
                            }
                            else if (oldEmployeeMappingHistory != null && newEmployeeMappingHistory != null)
                            {
                                Employee newEmployee = db.Employee.FirstOrDefault(p => p.ID == newEmployeeMappingHistory.EmployeeId);
                                Employee oldEmployee = db.Employee.FirstOrDefault(p => p.ID == oldEmployeeMappingHistory.EmployeeId);
                                newTitleName = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == newEmployee.EmployeeTitleId).EmployeeTitleName;
                                OldTitlename = db.EmployeeTitle.FirstOrDefault(p => p.EmployeeTitleId == oldEmployee.EmployeeTitleId).EmployeeTitleName;
                                string newIsUsedDisplay = newEmployeeMappingHistory.IsUsed == true ? "Yes" : "No";
                                string oldIsUsedDisplay = oldEmployeeMappingHistory.IsUsed == true ? "Yes" : "No";
                                titleAndNameDisplayModels.Add(new TitleAndNameDisplayModel { Flag = "NEW", EmployeeTitleName = newTitleName, EmployeeUsedName = newEmployee.FirstName + ' ' + newEmployee.LastName + " | " + "Is Used: " + newIsUsedDisplay });
                                titleAndNameDisplayModels.Add(new TitleAndNameDisplayModel { Flag = "OLD", EmployeeTitleName = OldTitlename, EmployeeUsedName = oldEmployee.FirstName + ' ' + oldEmployee.LastName + " | " + "Is Used: " + oldIsUsedDisplay });
                            }
                        }
                        var titleAndNameGroupList = from element in titleAndNameDisplayModels
                                                    group element by element.EmployeeTitleName
                                                          into groups
                                                    select groups.OrderBy(p => p.EmployeeTitleName).ToList();
                        string oldFinalValue = "", newFinalValue = "";
                        foreach (var titleAndNames in titleAndNameGroupList)
                        {
                            List<TitleAndNameDisplayModel> oldList = titleAndNames.Where(p => p.Flag == "OLD").ToList();
                            List<TitleAndNameDisplayModel> newList = titleAndNames.Where(p => p.Flag == "NEW").ToList();
                            List<string> oldEmployeeNames = oldList.Select(p => p.EmployeeUsedName).ToList();
                            string oldUnderEmployee = string.Join(',', oldEmployeeNames);
                            List<string> newEmployeeNames = newList.Select(p => p.EmployeeUsedName).ToList();
                            string newUnderEmployee = string.Join(',', newEmployeeNames);
                            oldFinalValue += "<b>" + titleAndNames.FirstOrDefault().EmployeeTitleName + "</b>" + "<br>" + oldUnderEmployee + "<br>";
                            newFinalValue += "<b>" + titleAndNames.FirstOrDefault().EmployeeTitleName + "</b>" + "<br>" + newUnderEmployee + "<br>";
                        }
                        if (oldFinalValue != newFinalValue)
                        {
                            HistoryDetailViewModel historyDetailAssignTo = new HistoryDetailViewModel();
                            historyDetailAssignTo.ColumnName = "Employee Title <img src='/images/modified.png' class='img-fluid' style='height: 21px;'>";
                            historyDetailAssignTo.NewValue = newFinalValue;
                            historyDetailAssignTo.OldValue = oldFinalValue;
                            historyDetailListViewModel.HistoryDetails.Add(historyDetailAssignTo);
                        }

                    }


                }
                response.Data = historyDetailListViewModel;
                response.Message = $"{CommonString.Success}";
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo ViewHistoryDetail - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"View History Detail {CommonString.Failed}";
            }
            return response;
        }


        public ApiResponseModel GetProjectBilling(SearchRequestModel searchRequest)
        {
            try
            {
                #region For Checking :ticket wise payroll cost  
                //var projectExcavation = db.Project.FirstOrDefault(P => P.ProjectId == Guid.Parse("7c0bdf2d-fb66-45e7-b5c7-f5b3967aacc6"));
                //var payrollCostOfExcavationProject = (from jt in db.JobTicket
                //                                      join jtemp in db.JobTicketEmployeeDetail on jt.JobTicketId equals jtemp.JobTicketId
                //                                      join uomcv in db.UOMforCustomerAndVendor on jtemp.UOMforCustomerAndVendorId equals uomcv.Id
                //                                      where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                //                                      join UPS in db.UserPayrollSetting on jtemp.EmployeeId equals UPS.UserId
                //                                      join b in db.FieldTicketBilingType on jt.BillingTypeId equals b.BilingTypeId into bb
                //                                      from BT in bb.DefaultIfEmpty()
                //                                      where
                //                                        jt.ProjectId == Guid.Parse("7c0bdf2d-fb66-45e7-b5c7-f5b3967aacc6") &&
                //                                        jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved &&
                //                                        jt.JobDate.Date >= projectExcavation.StartDate.Value.Date &&
                //                                        jt.JobDate.Date <= projectExcavation.TargetCompleteDate.Value.Date &&
                //                                        jt.BidClassId != null &&
                //                                        jt.BidItemId != null &&
                //                                        BT.BilingTypeName != "ChangeOrder"
                //                                      group new { uomcv, UPS, jtemp } by new { jt.ProjectId, jt.JobTicketId, jt.JobTicketNo } into g
                //                                      select new
                //                                      {
                //                                          JobTicketId = g.Key.JobTicketId,
                //                                          JobTicketNo = g.Key.JobTicketNo,
                //                                          TotalCost = g.Sum(x =>
                //                                              x.uomcv.UnitOfMeasureName == "Daily" ? x.UPS.DayRatePayRate :
                //                                              x.uomcv.UnitOfMeasureName == "Hourly" ? x.UPS.HourlyPayRate * x.jtemp.Hours :
                //                                              x.uomcv.UnitOfMeasureName == "OverTime" ? x.UPS.HourlyPayRate * (x.UPS.OTRate == 0 ? (decimal)1 : x.UPS.OTRate) * x.jtemp.Hours :
                //                                              0 // Default value for unexpected cases
                //                                          )
                //                                      }).ToList(); 
                #endregion

                ApiResponseModel response = new ApiResponseModel();
                ProjectBillingViewModellData projectListViewModelData = new ProjectBillingViewModellData();

                List<ProjectBillingViewModel> projectBillingLst = new List<ProjectBillingViewModel>();

                #region    OLD CODE
                ////IQueryable<ProjectBillingViewModel> projectBillingViews = (from p in db.Project
                ////                                                           where p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                           let currentProjectTotal = (from jt in db.JobTicket
                ////                                                                                      join b in db.FieldTicketBilingType on jt.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                                      from BT in bb.DefaultIfEmpty()
                ////                                                                                      where jt.ProjectId == p.ProjectId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                      && jt.BidClassId != null
                ////                                                                                      && jt.BidItemId != null
                ////                                                                                      && BT.BilingTypeName != "ChangeOrder"
                ////                                                                                      select jt.TotalJobTicketAmount).Sum()
                ////                                                           //let markupCurrentProjectTotal = p.IsRateFromMarkup == false ? currentProjectTotal : (currentProjectTotal + ((currentProjectTotal * p.ProfitMarginPercentage) / 100) + ((currentProjectTotal * p.OverHeadRatePercentage) / 100) + ((currentProjectTotal * p.TaxRatePercentage) / 100) + ((currentProjectTotal * p.BondRatePercentage) / 100))
                ////                                                           let tickets = (from a in db.JobTicket
                ////                                                                          join b in db.FieldTicketBilingType on a.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                          from BT in bb.DefaultIfEmpty()
                ////                                                                          where a.ProjectId == p.ProjectId && a.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                          && a.BidClassId != null
                ////                                                                          && a.BidItemId != null
                ////                                                                          && BT.BilingTypeName != "ChangeOrder"
                ////                                                                          select a.JobTicketId).Count()

                ////                                                           let totalBilledOut = (from a in db.JobTicket
                ////                                                                                 join id in db.JobTicketInvoiceDetail on a.JobTicketId equals id.JobTicketId
                ////                                                                                 join b in db.FieldTicketBilingType on a.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                                 from BT in bb.DefaultIfEmpty()
                ////                                                                                 where a.ProjectId == p.ProjectId && a.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                 && a.BidClassId != null
                ////                                                                                  && a.BidItemId != null
                ////                                                                                  && BT.BilingTypeName != "ChangeOrder"
                ////                                                                                 select id.IsTaxApply ? id.Total + id.Tax : id.Total).Sum()

                ////                                                           let payrollCost = (from jt in db.JobTicket
                ////                                                                              join jtemp in db.JobTicketEmployeeDetail on jt.JobTicketId equals jtemp.JobTicketId
                ////                                                                              join uomcv in db.UOMforCustomerAndVendor on jtemp.UOMforCustomerAndVendorId equals uomcv.Id
                ////                                                                              where uomcv.Status == (int)StatusEnum.Active && uomcv.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                              join UPS in db.UserPayrollSetting on jtemp.EmployeeId equals UPS.UserId
                ////                                                                              join b in db.FieldTicketBilingType on jt.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                              from BT in bb.DefaultIfEmpty()
                ////                                                                              where
                ////                                                                                jt.ProjectId == p.ProjectId && jt.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                               && jt.JobDate.Date >= p.StartDate.Value.Date && jt.JobDate.Date <= p.TargetCompleteDate.Value.Date
                ////                                                                               && jt.BidClassId != null
                ////                                                                               && jt.BidItemId != null
                ////                                                                               && BT.BilingTypeName != "ChangeOrder"
                ////                                                                              group new { uomcv, UPS, jtemp } by jt.ProjectId into g
                ////                                                                              select g.Sum(x =>
                ////                                                                                  x.uomcv.UnitOfMeasureName == "Daily" ? x.UPS.DayRatePayRate :
                ////                                                                                  x.uomcv.UnitOfMeasureName == "Hourly" ? x.UPS.HourlyPayRate * x.jtemp.Hours :
                ////                                                                                  x.uomcv.UnitOfMeasureName == "OverTime" ? x.UPS.HourlyPayRate * (x.UPS.OTRate == 0 ? (decimal)1 : x.UPS.OTRate) * x.jtemp.Hours :
                ////                                                                                  0 // Default value for unexpected cases
                ////                                                                              )).FirstOrDefault()
                ////                                                           let invoiceCost = (from po in db.PurchaseOrder
                ////                                                                              join poi in db.PurchaseOrderInvoices on po.PurchaseOrderId equals poi.PurchaseOrderId
                ////                                                                              join vm in db.VendorMaster on poi.VendorId equals vm.Id
                ////                                                                              join b in db.FieldTicketBilingType on po.BillingTypeId equals b.BilingTypeId into bb
                ////                                                                              from BT in bb.DefaultIfEmpty()
                ////                                                                              where po.ProjectId == p.ProjectId
                ////                                                                                    && BT.BilingTypeName != "ChangeOrder"
                ////                                                                                    && po.Status == (int)StatusEnum.Active
                ////                                                                                    && po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                                    && !db.ProcessBill
                ////                                                                                        .Where(pb => pb.Status != (int)StatusEnum.Deleted && pb.VendorName == vm.VendorName)
                ////                                                                                        .Select(pb => pb.InvoiceNo.ToLower())
                ////                                                                                        .Contains(poi.InvoiceNo.ToLower())
                ////                                                                              group poi by po.ProjectId into g
                ////                                                                              select g.Sum(x => x.GrandTotal)).FirstOrDefault()
                ////                                                                              // OLD CODE ///
                ////                                                           ////let openPOCost = (from po in db.PurchaseOrder
                ////                                                           ////                  join b in db.FieldTicketBilingType on po.BillingTypeId equals b.BilingTypeId into bb
                ////                                                           ////                  from BT in bb.DefaultIfEmpty()
                ////                                                           ////                  where po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                           ////                        && po.POStatus == (int)POStatusEnum.Open
                ////                                                           ////                        && po.POCriteriaStatus != 0
                ////                                                           ////                        && po.Status != (int)StatusEnum.Deleted
                ////                                                           ////                        && po.ProjectId == p.ProjectId
                ////                                                           ////                        && BT.BilingTypeName != "ChangeOrder"
                ////                                                           ////                  select po.GrandTotal).Sum()

                ////                                                           #region New Code //// Open PO CurrentCost ////
                ////                                                           //// Equipments
                ////                                                           let EquipmentsAmt = (from po in db.PurchaseOrder
                ////                                                                         join fbt in db.FieldTicketBilingType on po.BillingTypeId equals fbt.BilingTypeId
                ////                                                                         join jted in db.JobTicketEquipmentsDetail on po.PurchaseOrderId equals jted.PurchaseOrderId
                ////                                                                         join jt in db.JobTicket on jted.JobTicketId equals jt.JobTicketId
                ////                                                                         join pod in db.PurchaseOrderDetail on new { AA = jted.PurchaseOrderId ?? Guid.Empty, BB = jted.EquipmentId ?? Guid.Empty } equals new { AA = pod.PurchaseOrderId, BB = pod.ItemCodeId }
                ////                                                                         where po.ProjectId == p.ProjectId
                ////                                                                               && po.POStatus == (int)POStatusEnum.Open
                ////                                                                               && po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                                               && po.POCriteriaStatus != 0
                ////                                                                               && po.Status != (int)StatusEnum.Deleted
                ////                                                                               && fbt.BilingTypeName == "Bid"
                ////                                                                               && jt.ProjectId == p.ProjectId
                ////                                                                               && jt.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                ////                                                                         select new
                ////                                                                         {
                ////                                                                             FinalAmount = (pod.IsTaxApply == false
                ////                                                                                            ? (pod.Qty * pod.UnitPrice)
                ////                                                                                            : (db.ItemTaxRatesDetail
                ////                                                                                                .Where(itrd => itrd.ItemCodeId == jted.EquipmentId
                ////                                                                                                            && itrd.VendorId == po.VendorId
                ////                                                                                                            && itrd.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                ////                                                                                                .Sum(itrd => (pod.Qty * pod.UnitPrice * itrd.TaxRatePercentage) / 100)
                ////                                                                                                + (pod.Qty * pod.UnitPrice)))
                ////                                                                         }).Select(r=>r.FinalAmount).Sum()

                ////                                                           ////// Fleet
                ////                                                           //let FleetAmt = (from po in db.PurchaseOrder
                ////                                                           //              join fbt in db.FieldTicketBilingType on po.BillingTypeId equals fbt.BilingTypeId
                ////                                                           //              join jtft in db.JobTicketFleetDetail on po.PurchaseOrderId equals jtft.PurchaseOrderId
                ////                                                           //              join jt in db.JobTicket on jtft.JobTicketId equals jt.JobTicketId
                ////                                                           //              join pod in db.PurchaseOrderDetail on new { AA = jtft.PurchaseOrderId ?? Guid.Empty, BB=jtft.FleetId  } equals new { AA = pod.PurchaseOrderId, BB=pod.ItemCodeId }
                ////                                                           //              where po.ProjectId == p.ProjectId
                ////                                                           //                    && po.POStatus == (int)POStatusEnum.Open
                ////                                                           //                    && po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                           //                    && po.POCriteriaStatus != 0
                ////                                                           //                    && po.Status != (int)StatusEnum.Deleted
                ////                                                           //                    && fbt.BilingTypeName == "Bid"
                ////                                                           //                    && jt.ProjectId == p.ProjectId
                ////                                                           //                    && jt.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                ////                                                           //                select new
                ////                                                           //              {
                ////                                                           //                  FinalAmount = (pod.IsTaxApply == false
                ////                                                           //                                 ? (pod.Qty * pod.UnitPrice)
                ////                                                           //                                 : (db.ItemTaxRatesDetail
                ////                                                           //                                     .Where(itrd => itrd.ItemCodeId == jtft.FleetId
                ////                                                           //                                                 && itrd.VendorId == po.VendorId
                ////                                                           //                                                 && itrd.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                ////                                                           //                                     .Sum(itrd => (pod.Qty * pod.UnitPrice * itrd.TaxRatePercentage) / 100)
                ////                                                           //                                     + (pod.Qty * pod.UnitPrice)))
                ////                                                           //              }).Select(r => r.FinalAmount).Sum()

                ////                                                           ////// Haul
                ////                                                           //let HaulAmt = (from po in db.PurchaseOrder
                ////                                                           //                join fbt in db.FieldTicketBilingType on po.BillingTypeId equals fbt.BilingTypeId
                ////                                                           //                join jthl in db.JobTicketHaulDetail on po.PurchaseOrderId equals jthl.PurchaseOrderId
                ////                                                           //                join jt in db.JobTicket on jthl.JobTicketId equals jt.JobTicketId
                ////                                                           //                join pod in db.PurchaseOrderDetail on new { AA = jthl.PurchaseOrderId ?? Guid.Empty, BB = jthl.HaulId } equals new { AA = pod.PurchaseOrderId, BB = pod.ItemCodeId }
                ////                                                           //                where po.ProjectId == p.ProjectId
                ////                                                           //                      && po.POStatus == (int)POStatusEnum.Open
                ////                                                           //                      && po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                           //                      && po.POCriteriaStatus != 0
                ////                                                           //                      && po.Status != (int)StatusEnum.Deleted
                ////                                                           //                      && fbt.BilingTypeName == "Bid"
                ////                                                           //                      && jt.ProjectId == p.ProjectId
                ////                                                           //                      && jt.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                ////                                                           //                select new
                ////                                                           //                {
                ////                                                           //                    FinalAmount = (pod.IsTaxApply == false
                ////                                                           //                                 ? (pod.Qty * pod.UnitPrice)
                ////                                                           //                                 : (db.ItemTaxRatesDetail
                ////                                                           //                                     .Where(itrd => itrd.ItemCodeId == jthl.HaulId
                ////                                                           //                                                 && itrd.VendorId == po.VendorId
                ////                                                           //                                                 && itrd.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                ////                                                           //                                     .Sum(itrd => (pod.Qty * pod.UnitPrice * itrd.TaxRatePercentage) / 100)
                ////                                                           //                                     + (pod.Qty * pod.UnitPrice)))
                ////                                                           //                }).Select(r => r.FinalAmount).Sum()
                ////                                                           ////// Service
                ////                                                           //let ServiceAmt = (from po in db.PurchaseOrder
                ////                                                           //               join fbt in db.FieldTicketBilingType on po.BillingTypeId equals fbt.BilingTypeId
                ////                                                           //               join jtsd in db.JobTicketServiceDetail on po.PurchaseOrderId equals jtsd.PurchaseOrderId
                ////                                                           //               join jt in db.JobTicket on jtsd.JobTicketId equals jt.JobTicketId
                ////                                                           //               join pod in db.PurchaseOrderDetail on new { AA = jtsd.PurchaseOrderId ?? Guid.Empty, BB = jtsd.ServiceId } equals new { AA = pod.PurchaseOrderId, BB = pod.ItemCodeId }
                ////                                                           //               where po.ProjectId == p.ProjectId
                ////                                                           //                     && po.POStatus == (int)POStatusEnum.Open
                ////                                                           //                     && po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                           //                     && po.POCriteriaStatus != 0
                ////                                                           //                     && po.Status != (int)StatusEnum.Deleted
                ////                                                           //                     && fbt.BilingTypeName == "Bid"
                ////                                                           //                     && jt.ProjectId == p.ProjectId
                ////                                                           //                     && jt.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                ////                                                           //               select new
                ////                                                           //               {
                ////                                                           //                   FinalAmount = (pod.IsTaxApply == false
                ////                                                           //                                ? (pod.Qty * pod.UnitPrice)
                ////                                                           //                                : (db.ItemTaxRatesDetail
                ////                                                           //                                    .Where(itrd => itrd.ItemCodeId == jtsd.ServiceId
                ////                                                           //                                                && itrd.VendorId == po.VendorId
                ////                                                           //                                                && itrd.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                ////                                                           //                                    .Sum(itrd => (pod.Qty * pod.UnitPrice * itrd.TaxRatePercentage) / 100)
                ////                                                           //                                    + (pod.Qty * pod.UnitPrice)))
                ////                                                           //               }).Select(r => r.FinalAmount).Sum()
                ////                                                           ////// Material
                ////                                                           //let MaterialAmt = (from po in db.PurchaseOrder
                ////                                                           //                  join fbt in db.FieldTicketBilingType on po.BillingTypeId equals fbt.BilingTypeId
                ////                                                           //                  join jtmtd in db.JobTicketMaterialDetail on po.PurchaseOrderId equals jtmtd.PurchaseOrderId
                ////                                                           //                  join jt in db.JobTicket on jtmtd.JobTicketId equals jt.JobTicketId
                ////                                                           //                  join pod in db.PurchaseOrderDetail on new { AA = jtmtd.PurchaseOrderId ?? Guid.Empty, BB = jtmtd.MaterialId } equals new { AA = pod.PurchaseOrderId, BB = pod.ItemCodeId }
                ////                                                           //                  where po.ProjectId == p.ProjectId
                ////                                                           //                        && po.POStatus == (int)POStatusEnum.Open
                ////                                                           //                        && po.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                ////                                                           //                        && po.POCriteriaStatus != 0
                ////                                                           //                        && po.Status != (int)StatusEnum.Deleted
                ////                                                           //                        && fbt.BilingTypeName == "Bid"
                ////                                                           //                        && jt.ProjectId == p.ProjectId
                ////                                                           //                        && jt.ApprovedStatus != (int)ApprovedStatusEnum.Rejected
                ////                                                           //                  select new
                ////                                                           //                  {
                ////                                                           //                      FinalAmount = (pod.IsTaxApply == false
                ////                                                           //                                   ? (pod.Qty * pod.UnitPrice)
                ////                                                           //                                   : (db.ItemTaxRatesDetail
                ////                                                           //                                       .Where(itrd => itrd.ItemCodeId == jtmtd.MaterialId
                ////                                                           //                                                   && itrd.VendorId == po.VendorId
                ////                                                           //                                                   && itrd.ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                ////                                                           //                                       .Sum(itrd => (pod.Qty * pod.UnitPrice * itrd.TaxRatePercentage) / 100)
                ////                                                           //                                       + (pod.Qty * pod.UnitPrice)))
                ////                                                           //                  }).Select(r => r.FinalAmount).Sum()
                ////                                                           #endregion

                ////                                                           orderby p.CreatedDate descending
                ////                                                           select new ProjectBillingViewModel()
                ////                                                           {
                ////                                                               ProjectId = p.ProjectId,
                ////                                                               ProjectName = p.ProjectName,
                ////                                                               ProjectTotal = p.TotalPriceToCustomer,
                ////                                                               ProjectCost = p.TotalRawUnitCost,
                ////                                                               Profitmargin = p.TotalPriceToCustomer != 0 ? (p.TotalPriceToCustomer - p.TotalRawUnitCost) / p.TotalPriceToCustomer * 100 : 0,
                ////                                                               //CurrentProjectTotal = p.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal,
                ////                                                               CurrentProjectTotal = currentProjectTotal,
                ////                                                               ////CurrentProjectCost = (payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (openPOCost != null ? openPOCost : 0),
                ////                                                               CurrentProjectCost = (payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (EquipmentsAmt != null ? EquipmentsAmt : 0) ,
                ////                                                               //ProfitMargin = (p.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal) != 0 ?
                ////                                                               //                 (((p.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal) -
                ////                                                               //                      ((payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (openPOCost != null ? openPOCost : 0))) /
                ////                                                               //                      (p.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal)) * 100 : 0,//  ((CurrentProjectTotal- CurrentProjectCost) / CurrentProjectCost) * 100
                ////                                                               ProfitMargin = (currentProjectTotal) != 0 ?
                ////                                                                                (((currentProjectTotal) -
                ////                                                                                     ((payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (EquipmentsAmt != null ? EquipmentsAmt : 0))) /
                ////                                                                                     (currentProjectTotal)) * 100 : 0,//  ((CurrentProjectTotal- CurrentProjectCost) / CurrentProjectCost) * 100

                ////                                                               // RemainingTotal = p.TotalPriceToCustomer - (p.IsRateFromMarkup == false ? currentProjectTotal : markupCurrentProjectTotal),
                ////                                                               RemainingTotal = p.TotalPriceToCustomer - currentProjectTotal,
                ////                                                               RemainingCost = p.TotalRawUnitCost - ((payrollCost != null && payrollCost.HasValue ? payrollCost.Value : 0) + (invoiceCost == null ? 0 : invoiceCost) + (EquipmentsAmt != null ? EquipmentsAmt : 0)), //CurrentProjectCost
                ////                                                               Tickets = tickets,
                ////                                                               TotalBilledOut = totalBilledOut,
                ////                                                               RemainingBillOut = p.TotalPriceToCustomer - totalBilledOut,
                ////                                                           });
                #endregion

                db.LoadStoredProc("dbo.SP_Get_ProjectBillingList")
                  .ExecuteStoredProc((handler) =>
                  {
                      projectBillingLst = handler.ReadToList<ProjectBillingViewModel>().ToList();
                  });

                projectBillingLst.ForEach(p =>
                {
                    p.CurrentProfitMargin = p.CurrentProjectTotal != 0 ? ((p.CurrentProjectTotal - p.CurrentProjectCost) / p.CurrentProjectTotal) * 100 : 0;
                    p.RemainingCost = p.RemainingCost - p.CurrentProjectCost;
                });


                var projectBillingViews = projectBillingLst.AsQueryable();

                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    projectBillingViews = projectBillingViews.Where(e => e.ProjectName.ToLower().Contains(searchRequest.searchText.ToLower()) ||
                                                e.ProjectTotal.ToString().Contains(searchRequest.searchText) ||
                                                e.ProjectCost.ToString().Contains(searchRequest.searchText) ||
                                                e.Profitmargin.ToString().Contains(searchRequest.searchText) ||
                                                e.CurrentProjectTotal.ToString().Contains(searchRequest.searchText) ||
                                                e.CurrentProjectCost.ToString().Contains(searchRequest.searchText) ||
                                                 e.CurrentProfitMargin.ToString().Contains(searchRequest.searchText) ||
                                                e.RemainingTotal.ToString().Contains(searchRequest.searchText) ||
                                                e.RemainingCost.ToString().Contains(searchRequest.searchText) ||
                                                e.Tickets.ToString().Contains(searchRequest.searchText) ||
                                                e.TotalBilledOut.ToString().Contains(searchRequest.searchText) ||
                                                e.RemainingBillOut.ToString().Contains(searchRequest.searchText)
                                                );
                }
                projectBillingViews = projectBillingViews.ApplyFiltering(searchRequest.request.Filters);
                projectListViewModelData.Total = projectBillingViews.Count();
                projectBillingViews = projectBillingViews.ApplySorting(searchRequest.request.Sorts);
                projectBillingViews = projectBillingViews.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                projectListViewModelData.Data = projectBillingViews.ToList();
                response.Data = projectListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetProjectBilling - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetTickets(Guid projectId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                List<TicketListVideModel> ticketListVideModels = (from p in db.Project
                                                                  join jt in db.JobTicket on p.ProjectId equals jt.ProjectId
                                                                  where p.ApprovedStatus == (int)ApprovedStatusEnum.Approved && jt.ProjectId == projectId
                                                                  orderby p.CreatedDate descending
                                                                  select new TicketListVideModel()
                                                                  {
                                                                      JobTicketNumber = jt.JobTicketNo
                                                                  }).ToList();
                response.Data = ticketListVideModels;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetTickets - {ex}");
                return null;
            }
        }


        public bool IsDuplicateCustomer(string customerName, long customerId)
        {
            try
            {
                bool Isdup = false;
                if (customerId > 0)
                    Isdup = db.Customer.Any(p => p.CustomerName == customerName && p.CustomerId != customerId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.Customer.Any(p => p.CustomerName == customerName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo IsDuplicateCustomer - {ex}");
                return false;
            }
        }

        public bool IsDuplicateCustomerForeman(string firstName, string lastName, Guid customerForemanId)
        {
            try
            {
                bool Isdup = false;
                if (customerForemanId != Guid.Empty)
                    Isdup = db.CustomerForeman.Any(p => p.FirstName == firstName && p.LastName == lastName && p.CustomerForemanId != customerForemanId && p.Status != (int)StatusEnum.Deleted);
                else
                    Isdup = db.CustomerForeman.Any(p => p.FirstName == firstName && p.LastName == lastName && p.Status != (int)StatusEnum.Deleted);
                return Isdup;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo IsDuplicateCustomerForeman - {ex}");
                return false;
            }
        }

        public ApiResponseModel SaveCustomer(CustomerViewModel request, string changesMadeBy)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                string actionForHistory = "";
                Customer customer;
                if (request.CustomerId > 0)//Update
                {
                    customer = db.Customer.FirstOrDefault(p => p.CustomerId == request.CustomerId);
                    customer.UpdatedBy = request.UpdatedBy;
                    customer.UpdatedDate = request.UpdatedDate;
                    db.Entry(customer).State = EntityState.Modified;
                    actionForHistory = CommonString.Edited;
                }
                else //Insert
                {
                    customer = new Customer
                    {
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.Customer.Add(customer);
                    actionForHistory = CommonString.Added;
                }
                customer.CustomerName = request.CustomerName;
                customer.Phone = request.Phone;
                customer.Email = !string.IsNullOrEmpty(request.Email) ? request.Email.ToLower() : request.Email;
                //customer.Email = request.Email.ToLower();
                customer.Description = request.Description;
                customer.Address = request.Address;
                customer.CityId = request.CityId;
                customer.StateId = request.StateId;
                customer.CountyId = request.CountyId;
                customer.ZipCode = request.ZipCode;
                customer.OvertimeRateEnabled = request.OvertimeRateEnabled;
                customer.OvertimeRate = request.OvertimeRate;
                customer.CustomerSalesTaxTypeId = request.CustomerSalesTaxTypeId;
                customer.CustomTaxRatesId = request.CustomTaxRatesId;
                customer.IsShowUOMStartEndDateInInvoice = request.IsShowUOMStartEndDateInInvoice;
                db.SaveChanges();
                #region Manage History Table - Inserting Record

                CustomerHistory editHistory = new CustomerHistory()
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customer.CustomerId,
                    EffectDate = DateTime.Now,
                    Action = actionForHistory,
                    ChangesMadeBy = changesMadeBy,
                    Notes = customer.Description,
                };
                db.CustomerHistory.Add(editHistory);

                #endregion
                db.SaveChanges();
                response.Message = $"Customer {CommonString.SaveMsg}";
                response.Data = customer.CustomerId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo SaveCustomer - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Customer {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel SaveCustomerForeman(CustomerForemanViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                CustomerForeman customerForeman;
                if (request.CustomerForemanId != Guid.Empty)//Update
                {
                    customerForeman = db.CustomerForeman.FirstOrDefault(p => p.CustomerForemanId == request.CustomerForemanId);
                    customerForeman.UpdatedBy = request.UpdatedBy;
                    customerForeman.UpdatedDate = request.UpdatedDate;
                    db.Entry(customerForeman).State = EntityState.Modified;
                }
                else //Insert
                {
                    customerForeman = new CustomerForeman
                    {
                        CustomerForemanId = Guid.NewGuid(),
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedDate,
                        Status = (int)StatusEnum.Active
                    };
                    db.CustomerForeman.Add(customerForeman);
                }
                customerForeman.FirstName = request.FirstName;
                customerForeman.LastName = request.LastName;
                customerForeman.CustomerId = request.CustomerId;
                customerForeman.Phone = request.Phone;
                customerForeman.Email = request.Email.ToLower();
                customerForeman.Address = request.Address;
                customerForeman.Description = request.Description;
                customerForeman.CityId = request.CityId;
                customerForeman.StateId = request.StateId;
                customerForeman.CountyId = request.CountyId;
                customerForeman.ZipCode = request.ZipCode;
                db.SaveChanges();
                response.Message = $"Customer Foreman {CommonString.SaveMsg}";
                response.Data = customerForeman.CustomerForemanId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CustomerForemanRepo SaveCustomerForeman - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Data = CommonString.InternalServerError;
            }
            return response;
        }

        public ApiResponseModel GetBidTicketsBilledOut(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                BidTicketsBilledOutViewModellData projectListViewModelData = new BidTicketsBilledOutViewModellData();
                IQueryable<BidTicketsBilledOutViewModel> projectBillingViews = (from P in db.Project
                                                                                join J in db.JobTicket on P.ProjectId equals J.ProjectId
                                                                                where J.BidClassId != null && J.BidItemId != null && J.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                                                                join C in db.Customer on P.CustomerId equals C.CustomerId into aa
                                                                                from C in aa.DefaultIfEmpty()
                                                                                join U in db.Users on J.CreatedBy equals U.ID into bb
                                                                                from U in bb.DefaultIfEmpty()
                                                                                join US in db.Employee on J.SupervisorId equals US.ID into cc
                                                                                from US in cc.DefaultIfEmpty()
                                                                                join L in db.LeaseLocation on J.LeaseLocationId equals L.LeaseLocationId into dd
                                                                                from L in dd.DefaultIfEmpty()
                                                                                join BT in db.FieldTicketBilingType on J.BillingTypeId equals BT.BilingTypeId into ee
                                                                                from BT in ee.DefaultIfEmpty()
                                                                                join BCM in db.BidClassMaster on J.BidClassId equals BCM.BidClassId into ff
                                                                                from BCM in ff.DefaultIfEmpty()
                                                                                join BIM in db.BidItemMaster on J.BidItemId equals BIM.BidItemId into gg
                                                                                from BIM in gg.DefaultIfEmpty()
                                                                                join JCT in db.JobClassType on J.JobClassTypeId equals JCT.JobClassTypeId into hh
                                                                                from JCT in hh.DefaultIfEmpty()
                                                                                join k in db.ProjectInvoiceJobTicketMapping on J.JobTicketId equals k.JobTicketId into kk
                                                                                from pijtm in kk.DefaultIfEmpty()
                                                                                where pijtm == null
                                                                                let invoiceNo = (from JI in db.JobTicketInvoice
                                                                                                 join JID in db.JobTicketInvoiceDetail on JI.Id equals JID.JobTicketInvoiceId
                                                                                                 where JID.JobTicketId == J.JobTicketId
                                                                                                 select JI.InvoiceNo)
                                                                                    .Distinct().ToList()
                                                                                where P.ProjectId == searchRequest.Id
                                                                                && BT.BilingTypeName != "ChangeOrder"
                                                                                select new BidTicketsBilledOutViewModel
                                                                                {
                                                                                    ProjectId = P.ProjectId,
                                                                                    JobTicketId = J.JobTicketId,
                                                                                    JobTicketNo = J.JobTicketNo,
                                                                                    ServiceDate = J.JobDate,
                                                                                    ProjectName = P.ProjectName,
                                                                                    CustomerName = C.CustomerName,
                                                                                    Supervisor = US.FirstName + " " + US.LastName,
                                                                                    OrderBy = U.FirstName + " " + U.LastName,
                                                                                    LeaseLocationName = L.LeaseLocationName,
                                                                                    AFENumber = J.AFENumber,
                                                                                    BilingTypeName = BT.BilingTypeName,
                                                                                    BidClassName = BCM.BidClassName,
                                                                                    BidItemName = BIM.BidItemName,
                                                                                    JobClassTypeName = JCT.JobClassTypeName,
                                                                                    InvoiceNo = string.Join(", ", invoiceNo.Distinct()),
                                                                                    InvoiceTotal = db.JobTicketInvoice
                                                                                    .Join(db.JobTicketInvoiceDetail, ji => ji.Id, jid => jid.JobTicketInvoiceId, (ji, jid) => new { ji.GrandTotal, jid.JobTicketId })
                                                                                    .Where(j => j.JobTicketId == J.JobTicketId)
                                                                                    .Select(j => j.GrandTotal)
                                                                                    .Distinct()
                                                                                    .Sum(),
                                                                                    ProjectTotal = P.TotalPriceToCustomer,
                                                                                    BidClassId = J.BidClassId.HasValue ? J.BidClassId.Value : Guid.Empty,
                                                                                    BidItemId = J.BidItemId.HasValue ? J.BidItemId.Value : Guid.Empty
                                                                                });
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    projectBillingViews = projectBillingViews.ToList().AsQueryable().Where(e => e.ProjectName.ToLower().Contains(searchTextLower) ||
                                                e.JobTicketNo.ToLower().ToString().Contains(searchTextLower) ||
                                                e.CustomerName.ToLower().ToString().Contains(searchTextLower) ||
                                                e.Supervisor.ToLower().ToString().Contains(searchTextLower) ||
                                                e.OrderBy.ToLower().ToString().Contains(searchTextLower) ||
                                                e.LeaseLocationName.ToLower().ToString().Contains(searchTextLower) ||
                                               (e.AFENumber != null && e.AFENumber.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BilingTypeName != null && e.BilingTypeName.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BidClassName != null && e.BidClassName.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BidItemName != null && e.BidItemName.ToLower().ToString().Contains(searchTextLower)) ||
                                                (e.JobClassTypeName != null && e.JobClassTypeName.ToLower().ToString().Contains(searchTextLower)) ||
                                                (e.InvoiceNo != null && e.InvoiceNo.ToLower().ToString().Contains(searchTextLower))
                                                );
                }

                if (projectBillingViews != null && projectBillingViews.Count() > 0)
                {
                    projectListViewModelData.InvoiceTotal = projectBillingViews.ToList().Sum(p => p.InvoiceTotal);
                    projectListViewModelData.ProjectTotal = projectBillingViews.ToList().FirstOrDefault().ProjectTotal;
                }

                projectBillingViews = projectBillingViews.ApplyFiltering(searchRequest.request.Filters);
                projectListViewModelData.Total = projectBillingViews.Count();
                projectBillingViews = projectBillingViews.ApplySorting(searchRequest.request.Sorts);
                projectBillingViews = projectBillingViews.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                projectListViewModelData.Data = projectBillingViews.ToList();
                response.Data = projectListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetBidTicketsBilledOut - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetBidTicketsBilledOutAmount(Guid projectId)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                IQueryable<BidTicketsBilledOutAmount> projectBillingViews = (from P in db.Project
                                                                             join J in db.JobTicket on P.ProjectId equals J.ProjectId
                                                                             where J.BidClassId != null && J.BidItemId != null
                                                                             join BT in db.FieldTicketBilingType on J.BillingTypeId equals BT.BilingTypeId into ee
                                                                             from BT in ee.DefaultIfEmpty()
                                                                                 //join k in db.ProjectInvoiceJobTicketMapping on J.JobTicketId equals k.JobTicketId into kk
                                                                                 //from pijtm in kk.DefaultIfEmpty()
                                                                                 //join pi in db.ProjectInvoice on P.ProjectId equals pi.ProjectId into pp
                                                                                 //from pi in pp.DefaultIfEmpty()
                                                                                 //where pijtm == null
                                                                             where P.ProjectId == projectId
                                                                             && BT.BilingTypeName != "ChangeOrder"
                                                                             select new BidTicketsBilledOutAmount
                                                                             {
                                                                                 //InvoiceTotal = db.JobTicketInvoice
                                                                                 //.Join(db.JobTicketInvoiceDetail, ji => ji.Id, jid => jid.JobTicketInvoiceId, (ji, jid) => new { ji.GrandTotal, jid.JobTicketId })
                                                                                 //.Where(j => j.JobTicketId == J.JobTicketId)
                                                                                 //.Select(j => j.GrandTotal)
                                                                                 //.Distinct()
                                                                                 //.Sum(),
                                                                                 InvoiceTotal = db.ProjectInvoice.Where(p => p.ProjectId == P.ProjectId).Select(p => p.GrandTotal).Sum(),
                                                                                 ProjectTotal = P.TotalPriceToCustomer,
                                                                                 InvoiceType = P.ProjectInvoiceType == 1 ? "Bid Class" : "Bid Item"
                                                                             });
                if (projectBillingViews != null && projectBillingViews.Count() > 0)
                {
                    BidTicketsBilledOutAmount bidTicketsBilledOutAmount = new BidTicketsBilledOutAmount();
                    bidTicketsBilledOutAmount.InvoiceTotal = projectBillingViews.ToList().FirstOrDefault().InvoiceTotal;
                    bidTicketsBilledOutAmount.ProjectTotal = projectBillingViews.ToList().FirstOrDefault().ProjectTotal;
                    bidTicketsBilledOutAmount.InvoiceType = projectBillingViews.ToList().FirstOrDefault().InvoiceType;
                    response.Data = bidTicketsBilledOutAmount;
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetBidTicketsBilledOutAmount - {ex}");
                return null;
            }
        }

        public ApiResponseModel GetInvoicedTickets(SearchRequestModel searchRequest)
        {
            try
            {
                ApiResponseModel response = new ApiResponseModel();
                SaveDoc doc = new SaveDoc();

                BidTicketsBilledOutViewModellData projectListViewModelData = new BidTicketsBilledOutViewModellData();
                IQueryable<BidTicketsBilledOutViewModel> projectBillingViews = (from P in db.Project
                                                                                join J in db.JobTicket on P.ProjectId equals J.ProjectId
                                                                                join C in db.Customer on P.CustomerId equals C.CustomerId into aa
                                                                                from C in aa.DefaultIfEmpty()
                                                                                join U in db.Users on J.CreatedBy equals U.ID into bb
                                                                                from U in bb.DefaultIfEmpty()
                                                                                join US in db.Employee on J.SupervisorId equals US.ID into cc
                                                                                from US in cc.DefaultIfEmpty()
                                                                                join L in db.LeaseLocation on J.LeaseLocationId equals L.LeaseLocationId into dd
                                                                                from L in dd.DefaultIfEmpty()
                                                                                join BT in db.FieldTicketBilingType on J.BillingTypeId equals BT.BilingTypeId into ee
                                                                                from BT in ee.DefaultIfEmpty()
                                                                                join BCM in db.BidClassMaster on J.BidClassId equals BCM.BidClassId into ff
                                                                                from BCM in ff.DefaultIfEmpty()
                                                                                join BIM in db.BidItemMaster on J.BidItemId equals BIM.BidItemId into gg
                                                                                from BIM in gg.DefaultIfEmpty()
                                                                                join JCT in db.JobClassType on J.JobClassTypeId equals JCT.JobClassTypeId into hh
                                                                                from JCT in hh.DefaultIfEmpty()
                                                                                join pijtm in db.ProjectInvoiceJobTicketMapping on J.JobTicketId equals pijtm.JobTicketId
                                                                                join pi in db.ProjectInvoice on pijtm.ProjectInvoiceId equals pi.Id
                                                                                where pi.Status == (int)StatusEnum.Active
                                                                                let invoiceNo = (from JI in db.JobTicketInvoice
                                                                                                 join JID in db.JobTicketInvoiceDetail on JI.Id equals JID.JobTicketInvoiceId
                                                                                                 where JID.JobTicketId == J.JobTicketId
                                                                                                 select JI.InvoiceNo)
                                                                                    .Distinct().ToList()
                                                                                where P.ProjectId == searchRequest.Id
                                                                                select new BidTicketsBilledOutViewModel
                                                                                {
                                                                                    ProjectId = P.ProjectId,
                                                                                    JobTicketId = J.JobTicketId,
                                                                                    JobTicketNo = J.JobTicketNo,
                                                                                    ServiceDate = J.JobDate,
                                                                                    ProjectName = P.ProjectName,
                                                                                    CustomerName = C.CustomerName,
                                                                                    Supervisor = US.FirstName + " " + US.LastName,
                                                                                    OrderBy = U.FirstName + " " + U.LastName,
                                                                                    LeaseLocationName = L.LeaseLocationName,
                                                                                    AFENumber = J.AFENumber,
                                                                                    BilingTypeName = BT.BilingTypeName,
                                                                                    BidClassName = BCM.BidClassName,
                                                                                    BidItemName = BIM.BidItemName,
                                                                                    JobClassTypeName = JCT.JobClassTypeName,
                                                                                    //InvoiceNo = string.Join(", ", invoiceNo.Distinct()),
                                                                                    InvoiceNo = Convert.ToString(pi.InvoiceNo),
                                                                                    InvoiceTotal = db.JobTicketInvoice
                                                                                    .Join(db.JobTicketInvoiceDetail, ji => ji.Id, jid => jid.JobTicketInvoiceId, (ji, jid) => new { ji.GrandTotal, jid.JobTicketId })
                                                                                    .Where(j => j.JobTicketId == J.JobTicketId)
                                                                                    .Select(j => j.GrandTotal)
                                                                                    .Distinct()
                                                                                    .Sum(),
                                                                                    ProjectTotal = P.TotalPriceToCustomer,
                                                                                    ProjectInvoiceId = pi.Id,
                                                                                    PrintWithTicketFileName = pi.PrintWithTicketFileName != "" ? _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(pi.PrintWithTicketFileName, ImageTypeEnum.ProjectInvoicePDF) : "",

                                                                                }).OrderByDescending(r => r.InvoiceNo);
                if (!string.IsNullOrEmpty(searchRequest.searchText))
                {
                    string searchTextLower = searchRequest.searchText.ToLower();
                    projectBillingViews = projectBillingViews.ToList().AsQueryable().Where(e => e.ProjectName.ToLower().Contains(searchTextLower) ||
                                                e.JobTicketNo.ToLower().ToString().Contains(searchTextLower) ||
                                                e.CustomerName.ToLower().ToString().Contains(searchTextLower) ||
                                                e.Supervisor.ToLower().ToString().Contains(searchTextLower) ||
                                                e.OrderBy.ToLower().ToString().Contains(searchTextLower) ||
                                                e.LeaseLocationName.ToLower().ToString().Contains(searchTextLower) ||
                                               (e.AFENumber != null && e.AFENumber.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BilingTypeName != null && e.BilingTypeName.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BidClassName != null && e.BidClassName.ToLower().ToString().Contains(searchTextLower)) ||
                                               (e.BidItemName != null && e.BidItemName.ToLower().ToString().Contains(searchTextLower)) ||
                                                (e.JobClassTypeName != null && e.JobClassTypeName.ToLower().ToString().Contains(searchTextLower)) ||
                                                (e.InvoiceNo != null && e.InvoiceNo.ToLower().ToString().Contains(searchTextLower))
                                                );
                }

                if (projectBillingViews != null && projectBillingViews.Count() > 0)
                {
                    projectListViewModelData.InvoiceTotal = projectBillingViews.ToList().Sum(p => p.InvoiceTotal);
                    projectListViewModelData.ProjectTotal = projectBillingViews.ToList().FirstOrDefault().ProjectTotal;
                }

                projectBillingViews = projectBillingViews.ApplyFiltering(searchRequest.request.Filters);
                projectListViewModelData.Total = projectBillingViews.Count();
                projectBillingViews = projectBillingViews.ApplySorting(searchRequest.request.Sorts);
                projectBillingViews = projectBillingViews.ApplyPaging(searchRequest.request.Page, searchRequest.request.PageSize);
                projectListViewModelData.Data = projectBillingViews.ToList();
                response.Data = projectListViewModelData;
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectRepo GetInvoicedTickets - {ex}");
                return null;
            }
        }


        public async Task<ApiResponseModel> CreateQuotePdf(GetSendQuoteDetailViewModel request, Guid currentUserId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var html = GetQuoteInvoicePdfContent(request);
                string fileName = request.ProjectNumber + "_" + Guid.NewGuid();
                string getfilename = fileName + ".pdf";
                await QuoteInvoicePDFGenerate(html, fileName, request.ProjectId, currentUserId);

                SaveDoc docs = new SaveDoc();
                string pdfUrl = _configuration.GetSection("BaseAPIURL").Value + "" + docs.GetImageURL(getfilename, ImageTypeEnum.QuoteInvoicePDF);

                GetSendQuoteViewModel sendQuote = new GetSendQuoteViewModel()
                {
                    ProjectId = request.ProjectId,
                    QuotePdfUrl = pdfUrl,
                    CustomerEmail = request.CustomerEmail
                };
                response.Data = sendQuote;
                response.Message = CommonString.QuoteInvoiceCreatedMsg;
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ProjectRepo CreateQuotePdf - {ex}");
            }
            return response;
        }

        public string GetQuoteInvoicePdfContent(GetSendQuoteDetailViewModel request)
        {
            var companyDetail = (from p in db.Company
                                 join sm in db.StateMaster on p.StateId equals sm.StateId into aa
                                 from stm in aa.DefaultIfEmpty()
                                 join cm in db.CountyMaster on p.CountyId equals cm.CountyId into bb
                                 from cunty in bb.DefaultIfEmpty()
                                 join cts in db.CityMaster on p.CityId equals cts.CityId into cc
                                 from ctymstr in cc.DefaultIfEmpty()
                                 select new CompanyDataViewModel
                                 {
                                     CompanyId = p.CompanyId,
                                     CompanyName = p.CompanyName,
                                     PhoneNo = p.PhoneNo,
                                     Address = p.Address,
                                     StateName = stm.StateName == null ? "" : stm.StateName,
                                     CountyName = cunty.CountyName == null ? "" : cunty.CountyName,
                                     CityName = ctymstr.CityName == null ? "" : ctymstr.CityName,
                                     Email = p.Email,
                                     ZipCode = p.ZipCode,
                                     Website = p.Website,
                                     LogoImageUrl = p.LogoImageUrl
                                 }).FirstOrDefault();

            string quoteInvoiceContent = string.Empty;

            StringBuilder FTHtml = new StringBuilder();
            SaveDoc docs = new SaveDoc();
            var LogoImagename = companyDetail.LogoImageUrl;
            var compurl = LogoImagename != null ? _configuration.GetSection("BaseAPIURL").Value + "" + docs.GetImageURL(LogoImagename, ImageTypeEnum.CompanyProfileLogo) : _configuration.GetSection("WebBaseUrl").Value + "" + "/images/NoImage103x52.png";
            if (!string.IsNullOrEmpty(compurl))
                compurl = CommonMethods.ImageUrlToBase64(compurl).Result;

            string quoteInvoicePath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, "InvoiceTemplate/ProjectQuote.html");

            using (System.IO.StreamReader file = new System.IO.StreamReader(quoteInvoicePath))
                quoteInvoiceContent = file.ReadToEnd();

            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompnayLogoSrc}", $"src='{compurl}'");
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyName}", companyDetail.CompanyName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyAddress}", companyDetail.Address);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyStateName}", companyDetail.StateName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyCountyName}", companyDetail.CountyName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyCityName}", companyDetail.CityName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyZipCode}", companyDetail.ZipCode);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyPhoneNo}", companyDetail.PhoneNo);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyWebsite}", companyDetail.Website);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{CompanyEmail}", companyDetail.Email);

            quoteInvoiceContent = quoteInvoiceContent.Replace("{CustomerName}", request.CustomerName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{Address}", request.Address);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{State}", request.StateName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{County}", request.CountyName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{City}", request.CityName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{ZipCode}", request.ZipCode);

            quoteInvoiceContent = quoteInvoiceContent.Replace("{QuoteDate}", request.QuoteDate);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{ProjectQuoteName}", request.ProjectQuoteName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{ProjectNumber}", request.ProjectNumber);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{ProjectStartDate}", !string.IsNullOrEmpty(request.StartingDate) ? DateTime.Parse(request.StartingDate).ToString("MMM dd, yyyy") : "");

            quoteInvoiceContent = quoteInvoiceContent.Replace("{CreatedByName}", request.CreatedByName);
            quoteInvoiceContent = quoteInvoiceContent.Replace("{LeaseLocationName}", request.LeaseLocationName);

            if (request.IsDefaultTemplate == false)
            {

                var tablebidclasshead = "<table width='100%' style='border: 0 none; margin-top: 20px; border-collapse: collapse;' cellpadding='5'>" +
                    "<tr style='border: 1px solid #000000; font-weight: bold; text-align: center;'>" +
                    "<td width='60%' style='border: 1px solid #000000;'>Bid Class</td>" +
                    "<td width='10%' style='border: 1px solid #000000;'>Quantity</td>" +
                    "<td width='30%' style='border: 1px solid #000000;'>Total</td></tr>";
                StringBuilder tblbidClss = new StringBuilder();
                tblbidClss.Append(tablebidclasshead);
                foreach (var item in request.BidClasses)
                {
                    tblbidClss.Append("<tbody>");
                    tblbidClss.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
                    tblbidClss.Append("<td style='border:1px solid #000000;text-align:left;'>" + item.BidClass + "</td>");
                    tblbidClss.Append("<td style='border:1px solid #000000;text-align:right;'>" + item.Qty + "</td>");
                    tblbidClss.Append("<td style='border:1px solid #000000;text-align:right;'>" + "$" + item.Total + "</td>");
                    tblbidClss.Append("</tr>");
                    tblbidClss.Append("</tbody>");
                }

                quoteInvoiceContent = quoteInvoiceContent.Replace("{tblbidclassItemData}", tblbidClss.ToString());
            }
            else
            {

                StringBuilder tblbidclass = new StringBuilder();

                foreach (var bidClass in request.BidClasses)
                {
                    tblbidclass.Append("<table width='100%' style='border:0 none; margin-top:20px; border-collapse:collapse;' cellpadding='5'> <tr style='border: 1px solid #000000; font-weight: normal; text-align: left;'><td width='100%' style='border: 1px solid #000000;' colspan='3'>Bid Class: " + bidClass.BidClass + "</td></tr></table>");

                    foreach (var item in bidClass.BidItems)
                    {
                        var tablebidItemHead = "<table width='100%' style='border: 0 none; margin-top: 10px; border-collapse: collapse;' cellpadding='5'>" +
                            "<tr style='border: 1px solid #000000; font-weight: bold; text-align: center;'>" +
                            "<td width='65%' style='border: 1px solid #000000;'>Bid Item</td>" +
                            "<td width='10%' style='border: 1px solid #000000;'>Quantity</td>" +
                            "<td width='15%' style='border: 1px solid #000000;'>Unit Price</td>" +
                            "<td width='15%' style='border: 1px solid #000000;'>Total</td></tr>";
                        tblbidclass.Append(tablebidItemHead);
                        tblbidclass.Append("<tbody>");
                        tblbidclass.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
                        tblbidclass.Append("<td style='border:1px solid #000000;text-align:left;'>" + item.BidItem + "</td>");
                        tblbidclass.Append("<td style='border:1px solid #000000;text-align:right;'>" + item.Qty + "</td>");
                        tblbidclass.Append("<td style='border:1px solid #000000;text-align:right;'>" + "$" + item.UnitPrice + "</td>");
                        tblbidclass.Append("<td style='border:1px solid #000000;text-align:right;'>" + "$" + item.Total + "</td>");
                        tblbidclass.Append("</tr>");

                    }
                    tblbidclass.Append("<tr style='border:1px solid #000000; vertical-align:top;'>");
                    tblbidclass.Append("<td style='border:1px solid #000000;'></td>");
                    tblbidclass.Append("<td style='border:1px solid #000000;'></td>");
                    tblbidclass.Append("<td style='border:1px solid #000000;text-align:right;'>Subtotal</td>");
                    tblbidclass.Append("<td style='border:1px solid #000000;text-align:right;'>" + bidClass.SubTotal + "</td>");
                    tblbidclass.Append("</tr>");
                    tblbidclass.Append("</tbody>");
                    tblbidclass.Append("</table>");
                }

                quoteInvoiceContent = quoteInvoiceContent.Replace("{tblbidclassItemData}", tblbidclass.ToString());
            }

            quoteInvoiceContent = quoteInvoiceContent.Replace("{SubTotal}", "$" + request.SubTotal.ToString("0.00"));
            quoteInvoiceContent = quoteInvoiceContent.Replace("{TotalTax}", "$" + request.Tax.ToString("0.00"));
            quoteInvoiceContent = quoteInvoiceContent.Replace("{Total}", "$" + request.Total.ToString("0.00"));

            //quoteInvoiceContent = quoteInvoiceContent.Replace("{pagebreak}", "<div style='page-break-after:always !important;'>&nbsp;</div>");

            return quoteInvoiceContent;
        }

        public async Task QuoteInvoicePDFGenerate(string html, string fileName, Guid projectId, Guid currentuserId)
        {
            string imgSubFolder = "QuotePdf";

            var folderPath = System.IO.Path.Combine(_hostEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", imgSubFolder));
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }

            if (html != string.Empty)
            {
                string filename = "/" + fileName.ToString() + ".pdf";

                var renderer = new HtmlToPdf();
                renderer.PrintOptions = new PdfPrintOptions
                {
                    DPI = 300
                };
                var pdf = await renderer.RenderHtmlAsPdfAsync(html);

                byte[] FTpdf = pdf.BinaryData;

                SaveDoc doc = new SaveDoc();
                var project = db.Project.FirstOrDefault(p => p.ProjectId == projectId);
                if (project != null)
                {
                    if (!string.IsNullOrEmpty(project.QuoteInvoiceFileName))
                    {
                        try
                        {
                            doc.DeleteImage(project.QuoteInvoiceFileName, ImageTypeEnum.QuoteInvoicePDF, _hostingEnvironment);
                        }
                        catch
                        {
                        }
                    }

                    System.IO.FileStream FTfiles = System.IO.File.Create(folderPath + filename);
                    FTfiles.Write(FTpdf, 0, FTpdf.Length);
                    FTfiles.Close();

                    project.QuoteInvoiceFileName = fileName.ToString() + ".pdf";
                    project.UpdatedBy = currentuserId;
                    project.UpdatedDate = DateTime.Now;
                    db.Entry(project).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }
        }

        public ApiResponseModel SendQuoteEmail(GetSendQuoteViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var project = db.Project.FirstOrDefault(p => p.ProjectId == request.ProjectId && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved);
                if (project != null)
                {
                    string customerEmail = db.Customer.FirstOrDefault(p => p.CustomerId == project.CustomerId)?.Email;
                    var companyDetail = _commonRepo.GetFirstCompanayData();
                    string webBaseUrl = _configuration.GetValue<string>("WebBaseUrl");

                    var custApproveRejectUrl = "<a href = " + webBaseUrl + "/ProjectCustomerApproval/CustomerApproval?projectId=" + project.ProjectId + " > Review and approve.</a>";

                    var path = _hostEnvironment.ContentRootPath + @"\Emailtemplates\SendQuote.html";
                    string readdata = File.ReadAllText(path);
                    var body = "";
                    body = Regex.Replace(readdata, "@TOTALQUOTE", "$" + project.TotalPriceToCustomer.ToString("N2"));
                    body = Regex.Replace(body, "@PROJECTNAME", project.ProjectName);
                    body = Regex.Replace(body, "@COMPANYNAME", companyDetail.CompanyName);
                    body = Regex.Replace(body, "@CUSTAPPROVEREJECTURL", custApproveRejectUrl);

                    string recEmail = string.IsNullOrEmpty(request.CustomerEmail) ? customerEmail : request.CustomerEmail;

                    string subject = $"Estimate {project.ProjectNumber} from {companyDetail.CompanyName}";

                    if (_emailHelper.SendEmail(recEmail, subject, body, "Rogue Energy Service"))
                    {
                        response.Message = "Mail sent to customer's Email address.";
                        response.Data = project.ProjectId;
                    }
                    else
                    {
                        response.Code = (int)HttpStatusCode.Forbidden;
                        response.Message = "Quote mail sending failed.";
                    }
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
                _logger.LogError($"ProjectRepo SendQuoteEmail - {ex}");
            }
            return response;
        }


        public ApiResponseModel GetQuoteCustomerApprovalData(Guid projectId)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                var project = db.Project.FirstOrDefault(p => p.ProjectId == projectId
                                            && p.ApprovedStatus == (int)ApprovedStatusEnum.Approved
                                            );
                if (project != null)
                {
                    if (project.CustomerApprovedSatus == (int)ApprovedStatusEnum.Pending)
                    {
                        SaveDoc docs = new SaveDoc();
                        string pdfUrl = _configuration.GetSection("BaseAPIURL").Value + "" + docs.GetImageURL(project.QuoteInvoiceFileName, ImageTypeEnum.QuoteInvoicePDF);

                        GetQuoteCustomerApprovalInfoViewModel quoteData = new GetQuoteCustomerApprovalInfoViewModel()
                        {
                            CompanyData = _commonRepo.GetFirstCompanayData(),
                            ProjectId = project.ProjectId,
                            QuoteTotal = project.TotalPriceToCustomer,
                            ProjectNumber = project.ProjectNumber,
                            ProjectName = project.ProjectName,
                            QuotePdfUrl = pdfUrl,
                            CustomerApprovedStatus = project.CustomerApprovedSatus
                        };
                        response.Data = quoteData;
                        response.Message = CommonString.Success;
                    }
                    else
                    {
                        response.Message = CommonString.QuoteAlreadyApproveOrRejected;
                        response.Code = (int)HttpStatusCode.Forbidden;
                    }
                }
                else
                {
                    response.Message = CommonString.NoRecordFound;
                    response.Code = (int)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = CommonString.InternalServerError;
                _logger.LogError($"ProjectRepo GetQuoteCustomerApprovalData - {ex}");
            }
            return response;
        }
    }
}
