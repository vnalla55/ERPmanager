using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class UOMforCustomerAndVendor
    {
        [Key]
        public Guid Id { get; set; }

        public Guid MeasureTypeId { get; set; }

        public Guid BaseUnitOfMeasureId { get; set; }

        public string UnitOfMeasureName { get; set; }

        //public Guid UnitOfMeasureId { get; set; }  old remove db

        [Column(TypeName = "decimal(18,2)")]
        public decimal NoOfBaseUnitOfMeasure { get; set; }

        public int PriceListTypeId { get; set; }

        public Nullable<long> VendorId { get; set; }

        public Nullable<long> CustomerId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

    }
}
