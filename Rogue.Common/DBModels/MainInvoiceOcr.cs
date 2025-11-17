using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class MainInvoiceOcr
    {
        [Key]
        public Guid Id { get; set; }
        public long VendorId { get; set; }
        public string DestinationField { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }
    }
}
