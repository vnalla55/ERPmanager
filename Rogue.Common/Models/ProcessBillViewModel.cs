using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class ProcessBillViewModel
    {
        public Guid ProcessBillId { get; set; }
        public long BillNo { get; set; }
        public string VendorName { get; set; }
        public string InvoiceNo { get; set; }
        public Nullable<DateTime> InvoiceDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string PoNo { get; set; }
        public decimal Total { get; set; }
        public string ImageName { get; set; }
        public string OriginalFileName { get; set; }
        public string PdfPath { get; set; }
        public string UploadedBy { get; set; }
        public DateTime UploadedDate { get; set; }
        public int TotalCount { get; set; }
        public bool? IsDuplicate { get; set; }
    }


    public class ProcessBillViewModelData
    {
        public List<ProcessBillViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class DeleteBills
    {
        [Required(ErrorMessage = "BillId is required.")]
        public List<Guid> BillIds { get; set; }

        public DeleteBills()
        {
            BillIds = new List<Guid>();
        }
    }

    public class ProcessBillDuplicateViewModel
    {
        public Guid ProcessBillId { get; set; }
        public bool IsDuplicate { get; set; }
        
    }
}
