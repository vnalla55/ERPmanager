using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class ItemListViewModel
    {
        public Guid Id { get; set; }

        public string ItemName { get; set; }

        public string SerialNumber { get; set; }
        public string StockedItems { get; set; }

        public string AttachToCustomerRate { get; set; }
        public string ItemDescription { get; set; }
        public string ItemDescriptionTitle { get; set; }
        public string IsTaxable { get; set; }

        public string GLCodeIdIncome { get; set; }

        public string GLCodeExpenseNonBillable { get; set; }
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

        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public int? ApprovedStatus { get; set; }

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

    public class ItemListViewModelData
    {
        public List<ItemListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
