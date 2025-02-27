using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobClassTypeBillingTypesMapping
    {
        [Key]
        public long Id { get; set; }

        public Guid JobClassTypeId { get; set; }

        public Guid BillingTypeId { get; set; }

    }
}
