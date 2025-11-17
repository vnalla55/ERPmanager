using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class VendorPaymentDetails
    {
        [Key]
        public Guid VendorPaymentId { get; set; }
        public Guid PaymentInfoId { get; set; }
        public Guid InvoiceId { get; set; }

        public decimal OpenAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public string BillComId { get; set; }
        public Nullable<int> PaymentStatus { get; set; }
        public Nullable<int> PaymentType { get; set; }
        public string SentPayId { get; set; }
        public Nullable<DateTime> CreatedTime { get; set; }
        public Nullable<DateTime> UpdatedTime { get; set; }

    }
}
