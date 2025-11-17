using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class VendorFinancialSetting
    {
        [Key]
        public Guid Id { get; set; }

        public Guid PaymentCycleId { get; set; }

        public Nullable<Guid> UnitOfMeasureId { get; set; }

        public int NoOfUOM { get; set; }
    }
}
