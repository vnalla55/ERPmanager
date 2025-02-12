using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderDocuments
    {
        [Key]
        public long DocumentId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public string FileName { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
