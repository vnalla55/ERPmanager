using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class MainInvoiceOcrViewModel
    {
        public Guid Id { get; set; }
        public long VendorId { get; set; }
        public string DestinationField { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public List<ChildInvoiceOcrViewModel> ChildInvoiceOcr { get; set; }
        public MainInvoiceOcrViewModel()
        {
            ChildInvoiceOcr = new List<ChildInvoiceOcrViewModel>();
        }
    }
    public class ChildInvoiceOcrViewModel
    {
        public Guid Id { get; set; }
        public Guid MainInvoiceOcrId { get; set; }
        public decimal Left { get; set; }
        public decimal Top { get; set; }
    }

    public class BillsVendorList
    {
        public long VendorId { get; set; }
        public string VendorName { get; set; }
    }

}
