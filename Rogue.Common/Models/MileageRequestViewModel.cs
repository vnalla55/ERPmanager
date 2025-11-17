using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class MileageRequestViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public Guid MileageSettingId { get; set; }
        public string Billable { get; set; }
        public decimal RatePerMile { get; set; }
        public decimal BillableRate { get; set; }
        public string Notes { get; set; }
        public Nullable<DateTime> Updateddate { get; set; }
        public Nullable<Guid> Updatedby { get; set; }
        public Nullable<DateTime> ApprovedDate { get; set; }
        public string ApprovedBy { get; set; }
        public Nullable<int> ApprovedStatus { get; set; }
        public string RejectReason { get; set; }
        public bool IsUsed { get; set; }
        public string CustomerNames { get; set; }
        public List<SelectListItem> ListOfEmployee { get; set; }
        public List<SelectListItem> ListOfMileageSetting { get; set; }
        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<string> Customers { get; set; }
        public string CustomersRequestIds { get; set; }
        public string CustomersIds
        {
            get
            {
                if (Customers != null)
                    return string.Join(",", Customers);
                else
                    return string.Empty;
            }
        }

        public MileageRequestViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfMileageSetting = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
        }
    }

    public class MileageRequestViewModelData
    {
        public List<MileageRequestListViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class MileageRequestListViewModel
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string Employeename { get; set; }
        public string Mileage { get; set; }
        public DateTime Date { get; set; }
        public Guid MileageSettingId { get; set; }
        public string Billable { get; set; }
        public decimal RatePerMile { get; set; }
        public decimal BillableRate { get; set; }
        public string ApprovedBy { get; set; }
        public Nullable<int> ApprovedStatus { get; set; }
        public string FieldTicketNumber { get; set; }
        public string RejectReason { get; set; } = string.Empty;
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
}
