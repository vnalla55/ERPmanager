using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class MileageRequestCustomerMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid MileageRequestId { get; set; }

        public long CustomerId { get; set; }
    }
}
