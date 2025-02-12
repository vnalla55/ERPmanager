using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BilingTypeBranchMapping
    {
        [Key]
        public long Id { get; set; }
        public Guid BilingTypeId { get; set; }
        public long BranchId { get; set; }
    }
}
