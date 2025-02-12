using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class MileageSettingCustomerMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid MileageSettingId { get; set; }

        public long CustomerId { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
