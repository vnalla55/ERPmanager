using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class Bundle
    {
        [Key]
        public Guid Id { get; set; }

        public string BundleName { get; set; }

        public Nullable<int> ItemType { get; set; }

        public string Sku { get; set; }

        public string SalesDescription { get; set; }

        public bool IsDisplayPrintingOrSending { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }
    }
}
