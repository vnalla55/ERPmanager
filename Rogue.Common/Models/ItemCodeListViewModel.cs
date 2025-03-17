using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ItemCodeListViewModel
    {
        public Guid ItemCodeId { get; set; }

        public string ItemCodeName { get; set; }

        public string ItemDescription { get; set; }

        public string ItemCategoryName { get; set; }
        public string ItemName { get; set; }
        public string ItemCategoryFullQualifiedName { get; set; }

        public string ItemClassName { get; set; }

        public string GLCodeIncome { get; set; }
        public string GLCodeExpenseNonBillable { get; set; }

        public string GLCodeExpense { get; set; }
        public string GLCodeInc { get; set; }
        public string GLNameInc { get; set; }
        public string GLCodeExp { get; set; }
        public string GLNameExp { get; set; }
        public string SerialNumber { get; set; }
        public string StockedItem { get; set; }
        public string CustomerRate { get; set; }
        public string IsTaxable { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; } = string.Empty;

        public int Status { get; set; }

        public string StatusText
        {
            get
            {
                if (Status == (int)StatusEnum.Active)
                    return "Active";
                else if (Status == (int)StatusEnum.InActive)
                    return "InActive";
                else
                    return "";
            }
        }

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
    }

    public class ItemCodeListViewModelData
    {
        public List<ItemCodeListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
