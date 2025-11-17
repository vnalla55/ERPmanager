using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BranchLocationJobTypeMapping
    {
        [Key]
        public long Id { get; set; }
        public Guid JobTypeId { get; set; }
        public long BranchId { get; set; }
    }
}
