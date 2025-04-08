using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class EmployeeTitleItemCodeMap
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid EmployeeTitleId { get; set; }

        [Required]
        public Guid ItemCodeId { get; set; }

        [Required]
        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        //[ForeignKey("EmployeeTitleId")]
        //public virtual EmployeeTitle EmployeeTitle { get; set; }

        //[ForeignKey("ItemCodeId")]
        //public virtual ItemCode ItemCode { get; set; }

        //[ForeignKey("UOMForCustomerAndVendorId")]
        //public virtual UOMforCustomerAndVendor UOMforCustomerAndVendor { get; set; }

        //[ForeignKey("ItemClassId")]
        //public virtual ItemClass ItemClass { get; set; }
    }

}
