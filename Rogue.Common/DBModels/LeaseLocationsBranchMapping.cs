using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class LeaseLocationsBranchMapping
    {
        [Key]
        public long Id { get; set; }
        public long BranchId { get; set; }
        public Guid LeaseLocationId { get; set; }
        public long CustomerId { get; set; }

    }
}
