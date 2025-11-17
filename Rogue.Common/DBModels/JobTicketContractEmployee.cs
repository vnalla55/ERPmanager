using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class JobTicketContractEmployee
    {
        [Key]
        public long Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid EmployeeId { get; set; }

        public Nullable<Guid> EmployeeTitleId { get; set; }

        public string EmployeeTitleName { get; set; }

        public int Hours { get; set; }

        public Guid UOMforCustomerAndVendorId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public bool IsTaxApply { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        public string Note { get; set; }

        public Nullable<Guid> RefId { get; set; }
    }

}
