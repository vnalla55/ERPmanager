using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobTicketDocuments
    {
        [Key]
        public long DocumentId { get; set; }
        public Guid JobTicketId { get; set; }
        public long? RowId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid? ItemCodeId { get; set; }
        public string FileName { get; set; }
        public string DisplayName { get; set; }
		public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
