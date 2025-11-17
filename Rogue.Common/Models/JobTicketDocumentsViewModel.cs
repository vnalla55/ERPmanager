using Microsoft.AspNetCore.Http;
using System;

namespace Rogue.Common.Models
{
    public class JobTicketDocumentsViewModel
    {
        public long DocumentId { get; set; }
        public long? RowId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid? ItemCodeId { get; set; }
        public Guid JobTicketId { get; set; }

        public string FileName { get; set; }
        public string DisplayName { get; set; }
        public string ImageBase64 { get; set; }

        public string ImageFullPath { get; set; }
		public double? Latitude { get; set; }
		public double? Longitude { get; set; }
        public string CityStateZip { get; set; }
        public string Country { get; set; }
        public string FormattedDate { get; set; }
        public string Street { get; set; }
		public string CreatedBy { get; set; }
        public string IsTimestamp { get; set; } 
        public DateTime? CreatedOn { get; set; }
        public IFormFile file { get; set; }
    }
}
