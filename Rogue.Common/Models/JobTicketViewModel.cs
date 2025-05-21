using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Rogue.Common.Models
{
    public class JobTicketViewModel
    {
        public Guid JobTicketId { get; set; }

        public string JobTicketNo { get; set; }

        public DateTime JobDate { get; set; }

        public long CustomerId { get; set; }

        public Nullable<Guid> BillingTypeId { get; set; }

        public string AFENumber { get; set; }

        public Nullable<Guid> SupervisorId { get; set; }

        public Guid CustomerForemanId { get; set; }

        public Nullable<Guid> JobClassTypeId { get; set; }

        public Guid LeaseLocationId { get; set; }
        public string LeaseLocationName { get; set; }
        public long ItemClassId { get; set; } = 0;
        public long? SubCustomerId { get; set; }

        public long BranchLocationId { get; set; }

        public string Description { get; set; }

        public string ApprovedBy { get; set; }

        public int ApprovedStatus { get; set; }

        public string RejectReason { get; set; }

        public decimal ContractEmployeeTotalAmount { get; set; }

        public decimal EmployeeDetailTotalAmount { get; set; }

        public decimal FleetDetailTotalAmount { get; set; }

        public decimal EquipmentsDetailTotalAmount { get; set; }

        public decimal HaulDetailTotalAmount { get; set; }

        public decimal ServiceDetailTotalAmount { get; set; }

        public decimal MaterialDetailTotalAmount { get; set; }

        public decimal TotalJobTicketAmount { get; set; }

        public decimal TaxPercentage { get; set; }
        public Nullable<Guid> ProjectId { get; set; }
        public Nullable<Guid> ChangeOrderId { get; set; }
        public Nullable<Guid> ProjectBidClassId { get; set; }
        public Nullable<Guid> ProjectBidItemId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public bool IsSaveAsDraft { get; set; }

        public List<string> EquipmentsPOListIds { get; set; }
        public List<string> FleetPOListIds { get; set; }

        public List<string> HaulPOListIds { get; set; }

        public List<string> ServicesPOListIds { get; set; }

        public List<string> MaterialPOListIds { get; set; }
        public Nullable<int> CustomerSalesTaxTypeId { get; set; }

        public Nullable<Guid> CustomTaxRatesId { get; set; }

        //public List<JobTicketContractEmployeeViewModel> JobTicketContractEmployeeViewModels { get; set; }

        public List<JobTicketEmployeeDetailViewModel> JobTicketEmployeeDetailViewModels { get; set; }

        //public List<JobTicketPerDiemRequestViewModel> JobTicketPerDiemRequestViewModels { get; set; }

        public JobTicketEquipmentsDetailViewModel JTEquipmentsDetailViewModels { get; set; }
        public List<JobTicketEquipmentsDetailViewModel> JobTicketEquipmentsDetailViewModels { get; set; }

        public List<JobTicketFleetDetailViewModel> JobTicketFleetDetailViewModels { get; set; }

        public JobTicketHaulDetailViewModel JTHaulDetailViewModels { get; set; }
        public List<JobTicketHaulDetailViewModel> JobTicketHaulDetailViewModels { get; set; }

        public JobTicketServiceDetailViewModel JTServiceDetailViewModels { get; set; }

        public List<JobTicketServiceDetailViewModel> JobTicketServiceDetailViewModels { get; set; }

        public JobTicketMaterialDetailViewModel JTMaterialDetailViewModels { get; set; }
        public List<JobTicketMaterialDetailViewModel> JobTicketMaterialDetailViewModels { get; set; }

        public List<JobTicketHistoryViewModel> JobTicketHistoryViewModels { get; set; }

        public FillPurchaseOrderNo FillPurchaseOrderNo { get; set; }

        public List<SelectListItem> ListOfCustomer { get; set; }

        public List<SelectListItem> ListOfLeaselocations { get; set; }

        public List<SelectListItem> ListOfSupervisor { get; set; }
        public long? SelectedItemClassId { get; set; }
        public List<long> ItemClassIds { get; set; }
        public string ItemClassIdsHeader { get; set; }

        public List<SelectListItem> ListOfClass { get; set; }
        public List<SelectListItem> ListOfSubCustomer { get; set; }

        public List<SelectListItem> ListOfBilingType { get; set; }

        public List<SelectListItem> ListOfCustomerForeman { get; set; }

        public List<SelectListJTItemOption> ListOfJobClassType { get; set; }

        public List<SelectListItem> ListOfBranchLocation { get; set; }

        public List<SelectListItem> ListOfPONumbers { get; set; }
        public List<SelectListItem> ListOfProjects { get; set; }
        public List<SelectListItem> ListChangeOrderRequest { get; set; }
        public List<SelectListItem> ListOfProjectBidClass { get; set; }
        public List<SelectListItem> ListOfProjectBidItems { get; set; }
        public List<CustomTaxRatesListViewModel> ListOfCustomTaxRates { get; set; }
        public List<JobTicketDocumentsViewModel> JobTicketDocumentsViewModels { get; set; }
        public Nullable<Guid> PreviousRecordId { get; set; }

        public Nullable<Guid> NextRecordId { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }
        public Dictionary<string, int> RequiredImageCountPerItemCode { get; set; } = new Dictionary<string, int>();

        public List<LineItemOption> AllLineItems
        {
            get
            {
                var all = new List<LineItemOption>();

                all.AddRange(JobTicketServiceDetailViewModels?.Select(x => new LineItemOption
                {
                    UniqueId = x.Id,
                    TabName = "Service",
                    POName = x.POName ?? "No PO",
                    PurchaseOrderId = x.PurchaseOrderId.ToString() ?? "",
                    ItemCodeId = x.ServiceId.ToString()
                }) ?? new List<LineItemOption>());

                all.AddRange(JobTicketEquipmentsDetailViewModels?.Select(x => new LineItemOption
                {
                    UniqueId = x.Id,
                    TabName = "Equipment",
                    POName = x.POName ?? "No PO",
                    PurchaseOrderId = x.PurchaseOrderId.ToString() ?? "",
                    ItemCodeId = x.EquipmentId.ToString()
                }) ?? new List<LineItemOption>());

                return all;
            }
        }
        public class LineItemOption
        {
            public long UniqueId { get; set; }
            public string TabName { get; set; }
            public string POName { get; set; }
            public string PurchaseOrderId { get; set; }
            public string ItemCodeId { get; set; }
        }


        public JobTicketViewModel()
        {
            //JobTicketContractEmployeeViewModels = new List<JobTicketContractEmployeeViewModel>();
            JobTicketEmployeeDetailViewModels = new List<JobTicketEmployeeDetailViewModel>();
            //JobTicketPerDiemRequestViewModels = new List<JobTicketPerDiemRequestViewModel>();
            JobTicketEquipmentsDetailViewModels = new List<JobTicketEquipmentsDetailViewModel>();
            JobTicketFleetDetailViewModels = new List<JobTicketFleetDetailViewModel>();
            JobTicketMaterialDetailViewModels = new List<JobTicketMaterialDetailViewModel>();
            JobTicketHaulDetailViewModels = new List<JobTicketHaulDetailViewModel>();
            JobTicketServiceDetailViewModels = new List<JobTicketServiceDetailViewModel>();
            JobTicketHistoryViewModels = new List<JobTicketHistoryViewModel>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfLeaselocations = new List<SelectListItem>();
            ListOfSupervisor = new List<SelectListItem>();
            ListOfBilingType = new List<SelectListItem>();
            ListOfCustomerForeman = new List<SelectListItem>();
            ListOfJobClassType = new List<SelectListJTItemOption>();
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfPONumbers = new List<SelectListItem>();
            EquipmentsPOListIds = new List<string>();
            FleetPOListIds = new List<string>();
            HaulPOListIds = new List<string>();
            ServicesPOListIds = new List<string>();
            MaterialPOListIds = new List<string>();
            FillPurchaseOrderNo = new FillPurchaseOrderNo();
            ListOfProjects = new List<SelectListItem>();
            ListOfProjectBidClass = new List<SelectListItem>();
            ListOfProjectBidItems = new List<SelectListItem>();
            ListOfCustomTaxRates = new List<CustomTaxRatesListViewModel>();
            ListChangeOrderRequest = new List<SelectListItem>();
            ListOfClass = new List<SelectListItem>();
            ListOfSubCustomer = new List<SelectListItem>();
            JobTicketDocumentsViewModels = new List<JobTicketDocumentsViewModel>();

        }

        public List<long> GetItemclassIdsByItemClassIdsHeader()
        {
            List<long> itemClassIds = new List<long>();
            if (!string.IsNullOrEmpty(ItemClassIdsHeader))
            {
                string[] itemClassIdArray = ItemClassIdsHeader.Split(',');
                foreach (var item in itemClassIdArray)
                {
                    if (long.TryParse(item, out long itemClassId))
                    {
                        itemClassIds.Add(itemClassId);
                    }
                }
            }
            return itemClassIds;
        }

        public string GetItemClassIdsHeaderByItemclassIds(List<long> itemClassIds)
        {
            string itemClassIdsHeader = string.Join(",", itemClassIds);
            return itemClassIdsHeader;
        }
    }
    public class SelectListJTItemOption
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public string IsTaxable { get; set; }
    }

    public class SelectListAFENumber
    {
        public Guid AFENumberId { get; set; }
        public string AFENumber { get; set; }
        public Guid LeaseLocationId { get; set; }
        public string LeaseLocationName { get; set; }
    }

}
