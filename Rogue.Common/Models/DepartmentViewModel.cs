using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class DepartmentViewModel : BaseViewModel
    {
        public Guid DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public string DepartmentNumber { get; set; }

        public List<long> BranchLocationIds { get; set; }

        public Guid DepartmentManagerId { get; set; }

        public Guid AlternateApproverId { get; set; }

        public List<SelectListItem> ListOfBranchLocation { get; set; }

        public List<SelectListItem> ListOfStatus { get; set; }

        public List<SelectListItem> ListOfDepartmentManager { get; set; }

        public List<SelectListItem> ListOfAlternateApprover { get; set; }

        public List<UnAssignedDepartmentsUser> UnAssignedDepartmentsUsers { get; set; }

        public long NoOfUsers { get; set; }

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

        public string DepartmentManager { get; set; }
        public string Branch { get; set; }
        public string AlternateApprover { get; set; }
        //[IgnoreDataMember]
        //public string IsViewOnly { get; set; }

        public DepartmentViewModel()
        {
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfStatus = new List<SelectListItem>();
            ListOfDepartmentManager = new List<SelectListItem>();
            ListOfAlternateApprover = new List<SelectListItem>();
            UnAssignedDepartmentsUsers = new List<UnAssignedDepartmentsUser>();
        }
    }


    public class DepartmentViewModelData
    {
        public List<DepartmentViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
