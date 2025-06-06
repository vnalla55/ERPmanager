using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Rogue.Common.Models
{
    public class EmployeeTitleViewModel : BaseViewModel
    {
        public Guid EmployeeTitleId { get; set; }

        public string EmployeeTitleName { get; set; }

        public bool IsSupervisor { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }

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
        public bool IsItem { get; set; }
        public Guid? ItemCodeId { get; set; }
        public EmployeeTitleViewModel()
        {
        }
    }

    public class EmployeeTitleViewModelData
    {
        public List<EmployeeTitleViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
