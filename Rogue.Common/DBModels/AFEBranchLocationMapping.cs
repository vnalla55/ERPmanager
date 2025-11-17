using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class AFEBranchLocationMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AFENumberId { get; set; }

        public long BranchLocationId { get; set; }
    }
}
