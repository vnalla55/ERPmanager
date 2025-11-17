using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class ReceivePaymentDetail
    {
        [Key]
        public long Id { get; set; }

        public Guid? ReceivePaymentId { get; set; }

        public Guid? InvoiceId { get; set; }

        public decimal? OpenAmount { get; set; }

        public decimal? AmountPaid { get; set; }
    }
}
