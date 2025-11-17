using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PerDiemRequestViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public Nullable<DateTime> Date { get; set; }
        public Guid PerDiemSettingId { get; set; }
        public string PerDiem { get; set; }
        public string Billable { get; set; }
        public decimal PayDiemRate { get; set; }
        public long CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal BillableRate { get; set; }
        public Guid UOMId { get; set; }
        public string UOMName { get; set; }
        public string Notes { get; set; }
        public string RejectReason { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }
        public List<SelectListItem> ListOfPerDiem { get; set; }

        public PerDiemRequestViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfPerDiem = new List<SelectListItem>();
        }
    }


    public class PerDiemRequestListViewModel
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public Nullable<DateTime> Date { get; set; }
        public Guid PerDiemSettingId { get; set; }
        public string PerDiem { get; set; }
        public string Billable { get; set; }
        public decimal PayDiemRate { get; set; }
        public string FieldTicketNumber { get; set; }
        public long CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal BillableRate { get; set; }
        public Guid UOMId { get; set; }
        public string UOMName { get; set; }
        public string Notes { get; set; }
        public string JobTicketNumber { get; set; }
        public Nullable<DateTime> ApprovedDate { get; set; }
        public string ApprovedBy { get; set; }
        public Nullable<int> ApprovedStatus { get; set; }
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
        public string RejectReason { get; set; } = string.Empty;

    }

    public class PerDiemRequestListViewModelData
    {
        public List<PerDiemRequestListViewModel> Data { get; set; }
        public int Total { get; set; }
    }


    public class PerDiemRequestData
    {
        public decimal BillableRate { get; set; }
        public decimal PerDiemRate { get; set; }
        public string PerDiemName { get; set; }
        public string UOMName { get; set; }
        public Guid UOMId { get; set; }
        public string UOMType { get; set; }
    }
}
