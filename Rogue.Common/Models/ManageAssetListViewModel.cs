using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ManageAssetListViewModel
    {
        public Guid Id { get; set; }   //AssignAssetId

        public Guid ItemCodeId { get; set; } //Consider This As AssetId In Our Coding Purpose

        public string AssetId { get; set; } // ItemCode Name

        public string ItemDescription { get; set; } //ItemCode Description

        public string Brand { get; set; }   // Make

        public DateTime PurchaseDate { get; set; }

        public int AssignedQty { get; set; }

        public Decimal Cost { get; set; }

        public string PurchasedFrom { get; set; }

        public string Model { get; set; }

        public string SerialOrVin { get; set; }

        public string BranchLocationName { get; set; }

        public string AssetLocationName { get; set; }

        public string AssetCategoryName { get; set; }

        public string DepartmentName { get; set; }

        public string AssignedToName { get; set; }  //SupervisorName Or EmployeeName

        public int AssetEventAndStatusId { get; set; }

        public string Status { get; set; }

        public string EventName { get; set; }

        public string Relation { get; set; }

        public string LeasedTo { get; set; } //CustomerName

        public string CustomerLocationName { get; set; } //Lease Location Name

        public Nullable<DateTime> CheckOutDate { get; set; }

        public Nullable<DateTime> DueDate { get; set; }

        public string Notes { get; set; }

        public string CreatedByName { get; set; }
        public bool IsTransactAsWhole { get; set; }
        public DateTime CreatedDate { get; set; }

        public int IsShowDeleteAction { get; set; }
        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; } = string.Empty;
    }

    public class ManageAssetListViewModelData
    {
        public List<ManageAssetListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
