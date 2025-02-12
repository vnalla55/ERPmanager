using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class TimeOffRequestViewModel
    {
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        public Nullable<Guid> SupervisorId { get; set; }

        public String SupervisorName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int ReasonId { get; set; }

        public string Description { get; set; }

        public decimal TotalHours { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public int Status { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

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

        public List<TimeOffRequestDetailViewModel> TimeOffRequestDetailViewModels { get; set; }

        public List<SelectListItem> ListOfEmployee { get; set; }

        //public List<SelectListItem> ListOfSupervisor { get; set; }

        public List<SelectListItem> ListOfReason { get; set; }

        public string EmployeeName { get; set; }

        public string Duration { get; set; }

        public TimeOffRequestViewModel()
        {
            TimeOffRequestDetailViewModels = new List<TimeOffRequestDetailViewModel>();
            ListOfEmployee = new List<SelectListItem>();
            //ListOfSupervisor = new List<SelectListItem>();
            ListOfReason = new List<SelectListItem>();
        }
    }

    public class TimeOffRequestDetailViewModel
    {
        public Guid Id { get; set; }

        public Guid TimeOffRequestId { get; set; }

        public DateTime TimeOfDay { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

        public TimeSpan SubTotal { get; set; }

        public string SubTotalText { get; set; }
        public string GetSubTotal
        {
            get
            {
                return SubTotal.Hours + " Hours " + SubTotal.Minutes + " Minutes";
            }
        }
    }

    public class TimeOffRequestListViewModelData
    {
        public List<TimeOffRequestListViewModel> Data { get; set; }

        public int Total { get; set; }
    }

    public class TimeOffRequestListViewModel
    {
        public Guid Id { get; set; }

        public string EmployeeName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal TotalHours { get; set; }

        public string TimeOffType { get; set; }

        public DateTime SubmittedOn { get; set; }

        public int ApprovedStatus { get; set; }

        public string Duration { get; set; }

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

        public string RejectReason { get; set; }
    }

    public class GetReasonAndSupervisorByEmployee
    {
        public List<SelectListItem> ListOfReason { get; set; }
        public string Supervisor { get; set; }

        public GetReasonAndSupervisorByEmployee()
        {
            ListOfReason = new List<SelectListItem>();
        }

    }

}
