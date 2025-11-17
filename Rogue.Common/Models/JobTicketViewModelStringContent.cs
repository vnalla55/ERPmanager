using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Rogue.Common.Models
{
    public class JobTicketViewModelStringContent
    {
        public string JobTicketId { get; set; }

        public string JobTicketNo { get; set; }

        public string JobDate { get; set; }

        public string CustomerId { get; set; }

        public string BillingTypeId { get; set; }

        public string AFENumber { get; set; }

        public string SupervisorId { get; set; }

        public string CustomerForemanId { get; set; }

        public string JobClassTypeId { get; set; }

        public string LeaseLocationId { get; set; }
        public string ItemClassId { get; set; }
        public string SubCustomerId { get; set; }

        public string BranchLocationId { get; set; }

        public string Description { get; set; }

        public string ApprovedBy { get; set; }

        public string ApprovedStatus { get; set; }

        public string RejectReason { get; set; }

        public string ContractEmployeeTotalAmount { get; set; }

        public string EmployeeDetailTotalAmount { get; set; }

        public string FleetDetailTotalAmount { get; set; }

        public string EquipmentsDetailTotalAmount { get; set; }

        public string HaulDetailTotalAmount { get; set; }

        public string ServiceDetailTotalAmount { get; set; }

        public string MaterialDetailTotalAmount { get; set; }

        public string TotalJobTicketAmount { get; set; }

        public string TaxPercentage { get; set; }
        public string ProjectId { get; set; }
        public string ChangeOrderId { get; set; }
        public string ProjectBidClassId { get; set; }
        public string ProjectBidItemId { get; set; }

        public string CreatedBy { get; set; }

        public string CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public string UpdatedDate { get; set; }

        public string IsSaveAsDraft { get; set; }

        public string EquipmentsPOListIds { get; set; }
        public string FleetPOListIds { get; set; }

        public string HaulPOListIds { get; set; }

        public string ServicesPOListIds { get; set; }

        public string MaterialPOListIds { get; set; }
        public Nullable<int> CustomerSalesTaxTypeId { get; set; }

        public string CustomTaxRatesId { get; set; }

        public string JobTicketContractEmployeeViewModels { get; set; }

        public string JobTicketEmployeeDetailViewModels { get; set; }

        public string JobTicketPerDiemRequestViewModels { get; set; }

        public string JTEquipmentsDetailViewModels { get; set; }
        public string JobTicketEquipmentsDetailViewModels { get; set; }

        public string JobTicketFleetDetailViewModels { get; set; }

        public string JTHaulDetailViewModels { get; set; }
        public string JobTicketHaulDetailViewModels { get; set; }

        public string JTServiceDetailViewModels { get; set; }
        public string JobTicketServiceDetailViewModels { get; set; }

        public string JTMaterialDetailViewModels { get; set; }
        public string JobTicketMaterialDetailViewModels { get; set; }

        public string JobTicketHistoryViewModels { get; set; }

        public string FillPurchaseOrderNo { get; set; }

        public string ListOfCustomer { get; set; }

        public string ListOfLeaselocations { get; set; }

        public string ListOfSupervisor { get; set; }
        public long? SelectedItemClassId { get; set; }
        public string ItemClassIds { get; set; }
        public string ItemClassIdsHeader { get; set; }

        public string ListOfClass { get; set; }

        public string ListOfBillingType { get; set; }

        public string ListOfCustomerForeman { get; set; }

        public string ListOfJobClassType { get; set; }

        public string ListOfBranchLocation { get; set; }

        public string ListOfPONumbers { get; set; }
        public string ListOfProjects { get; set; }
        public string ListChangeOrderRequest { get; set; }
        public string ListOfProjectBidClass { get; set; }
        public string ListOfProjectBidItems { get; set; }
        public string ListOfCustomTaxRates { get; set; }
        public List<JobTicketDocumentsViewModel> JobTicketDocumentsViewModels { get; set; }
        public string PreviousRecordId { get; set; }

        public string NextRecordId { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }

    }

}