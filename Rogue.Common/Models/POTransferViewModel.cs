using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class POTransferViewModel
    {
        public Guid PurchaseOrderId { get; set; }
        public Guid EmployeeId { get; set; }

        public DateTime TransferDate { get; set; }
        public Nullable<int> ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Nullable<Guid> BillingTypeId { get; set; }

        public Nullable<Guid> ProjectId { get; set; }

        public List<SelectListItem> ListOfEmployee { get; set; }

        public List<SelectListItem> ListOfBillingType { get; set; }

        public List<SelectListItem> ListOfProject { get; set; }

        public POTransferViewModel()
        {
            ListOfEmployee = new List<SelectListItem>();
            ListOfBillingType = new List<SelectListItem>();
            ListOfProject = new List<SelectListItem>();
        }
    }
}
