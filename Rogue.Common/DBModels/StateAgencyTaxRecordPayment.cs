using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class StateAgencyTaxRecordPayment
    {
        [Key]
        public Guid Id { get; set; }
        public Guid StateAgencyId { get; set; }
        public string Period { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPaidAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Note { get; set; }
        public int Status { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Nullable<Guid> UpdatedBy { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
