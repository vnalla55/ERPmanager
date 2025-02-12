using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class PaymentTerms
    {
        [Key]
        public Guid id { get; set; }

        public string billComId { get; set; }

        public string name { get; set; }

        public Nullable<int> netDue { get; set; }

        public Nullable<DateTime> createdTime { get; set; }

        public Nullable<DateTime> updatedTime { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }
        public Nullable<bool> QuickStatus { get; set; }
        public Nullable<int> DiscountDays { get; set; }
        public Nullable<DateTime> QuickCreatedDate { get; set; }
        public Nullable<DateTime> QuickUpdatedDate { get; set; }
        public int Status { get; set; }
    }
}
