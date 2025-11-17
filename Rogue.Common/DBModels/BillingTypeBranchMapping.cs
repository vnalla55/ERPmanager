using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BillingTypeBranchMapping
    {
        [Key]
        public long Id { get; set; }
        public Guid BillingTypeId { get; set; }
        public long BranchId { get; set; }
    }
}
