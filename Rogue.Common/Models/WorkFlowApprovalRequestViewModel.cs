using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class WorkFlowApprovalRequestViewModel : BaseViewModel
    {
        public int? Id { get; set; }
        public int ApprovalTypeId { get; set; }
        public string ApprovalName { get; set; }
        public int HierarchyLevel { get; set; }
        public Guid Approver1 { get; set; }
        public Guid AlterneteApprover1 { get; set; }
        public Nullable<Guid> Approver2 { get; set; }
        public Nullable<Guid> AlterneteApprover2 { get; set; }
        public Nullable<Guid> Approver3 { get; set; }
        public Nullable<Guid> AlterneteApprover3 { get; set; }
        public bool IsSendAlertAlternateApprover { get; set; }
        public bool IsApproversApproveOwntransactions { get; set; }
        public int MainBranchLocationId { get; set; }
        public int BranchLocationId { get; set; }
        public List<Guid> DepartmentId { get; set; }
        public Nullable<Guid> UserId { get; set; }
        public List<Guid> UserIds { get; set; } = new List<Guid>();
        public Nullable<Guid> BidClassId { get; set; }
        public List<Guid> BidClassIds { get; set; } = new List<Guid>();
        public Nullable<Guid> BidItemId { get; set; }
        public List<Guid> BidItemIds { get; set; } = new List<Guid>();
        public Nullable<Guid> AssetLocationId { get; set; }
        public List<Guid> AssetLocationIds { get; set; } = new List<Guid>();
        public Nullable<Guid> AssetCategoryId { get; set; }
        public List<Guid> AssetCategoryIds { get; set; } = new List<Guid>();
        public string BillableAsset { get; set; }
        public List<string> BillableAssets { get; set; } = new List<string>();
        public int ItemClassId { get; set; }
        public List<int> ItemClassIds { get; set; } = new List<int>();
        public int ItemCategoryId { get; set; }
        public List<int> ItemCategoryIds { get; set; } = new List<int>();
        public int CustomerId { get; set; }
        public List<int> CustomerIds { get; set; } = new List<int>();
        public Nullable<Guid> CustomerRepId { get; set; }
        public List<Guid> CustomerRepIds { get; set; } = new List<Guid>();
        public Nullable<Guid> CustomerLocationId { get; set; }
        public List<Guid> CustomerLocationIds { get; set; } = new List<Guid>();
        public Nullable<Guid> SupervisorId { get; set; }
        public List<Guid> SupervisorIds { get; set; } = new List<Guid>();
        public Nullable<Guid> JobClassTypeId { get; set; }
        public List<Guid> JobClassTypeIds { get; set; } = new List<Guid>();
        public Nullable<Guid> BillTypeId { get; set; }
        public List<Guid> BillTypeIds { get; set; } = new List<Guid>();
        public Nullable<Guid> ProjectId { get; set; }
        public List<Guid> ProjectIds { get; set; } = new List<Guid>();
        public Nullable<Guid> EmployeeId { get; set; }
        public List<Guid> EmployeeIds { get; set; } = new List<Guid>();
        public Nullable<Guid> EmployeeTitleId { get; set; }
        public List<Guid> EmployeeTitleIds { get; set; } = new List<Guid>();
        public Nullable<Guid> PaymentMethodId { get; set; }
        public List<Guid> PaymentMethodIds { get; set; } = new List<Guid>();
        public int VendorId { get; set; }
        public List<int> VendorIds { get; set; } = new List<int>();
        public Nullable<Guid> LeaseLocationId { get; set; }
        public List<Guid> LeaseLocationIds { get; set; } = new List<Guid>();
        public Nullable<decimal> FromAmount { get; set; }
        public Nullable<decimal> ToAmount { get; set; }
        public string AttachtoCustomerRate { get; set; }
        public decimal FromPayIncrease { get; set; }
        public decimal ToPayIncrease { get; set; }
        public int POTypeId { get; set; }
        public List<int> POTypeIds { get; set; } = new List<int>();
        public List<SelectListItem> ListOfApprovalType { get; set; }
        public List<SelectListItem> ListOfHierarchyLevel { get; set; }
        public List<SelectListItem> ListOfApprover { get; set; }
        public List<SelectListItem> ListOfBranchLocation { get; set; }
        public List<SelectListItem> ListOfDepartment { get; set; }
        public List<SelectListItem> ListOfBidClass { get; set; }
        public List<SelectListItem> ListOfBidItem { get; set; }
        public List<SelectListItem> ListOfAssetLocationItem { get; set; }
        public List<SelectListItem> ListOfAssetCategoryItem { get; set; }
        public List<SelectListItem> ListOfAssetBillable { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }
        public List<SelectListItem> ListOfItemCategory { get; set; }
        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<SelectListItem> ListOfCustomerRep { get; set; }
        public List<SelectListItem> ListOfSupervisor  { get; set; }
        public List<SelectListItem> ListOfJobClassType { get; set; }
        public List<SelectListItem> ListOfBillType { get; set; }
        public List<SelectListItem> ListOfProjects { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }
        public List<SelectListItem> ListOfEmployeeTitle { get; set; }
        public List<SelectListItem> ListOfPaymentMethod { get; set; }
        public List<SelectListItem> ListOfVendor { get; set; }
        public List<SelectListItem> ListOfLeaseLocation { get; set; }
        public List<SelectListItem> ListOfPOType { get; set; }
        public List<WorkFlowExemptedUsersMappingViewModel> WorkFlowExemptedUsersMappingViewModels { get; set; }

        public WorkFlowApprovalRequestViewModel()
        {
            ListOfApprovalType = new List<SelectListItem>();
            ListOfHierarchyLevel = new List<SelectListItem>();
            ListOfApprover = new List<SelectListItem>();
            WorkFlowExemptedUsersMappingViewModels = new List<WorkFlowExemptedUsersMappingViewModel>();
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfDepartment = new List<SelectListItem>();
            ListOfBidClass = new List<SelectListItem>();
            ListOfBidItem = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfItemCategory = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfCustomerRep = new List<SelectListItem>();
            ListOfJobClassType = new List<SelectListItem>();
            ListOfBillType = new List<SelectListItem>();
            ListOfSupervisor = new List<SelectListItem>();
            ListOfProjects = new List<SelectListItem>();
            ListOfEmployee = new List<SelectListItem>();
            ListOfEmployeeTitle = new List<SelectListItem>();
            ListOfPaymentMethod = new List<SelectListItem>();
            ListOfVendor = new List<SelectListItem>();
            ListOfLeaseLocation = new List<SelectListItem>();
            ListOfPOType = new List<SelectListItem>();
        }

    }
}
