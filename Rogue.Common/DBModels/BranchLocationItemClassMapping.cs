using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BranchLocationItemClassMapping
    {
        [Key]
        public long Id { get; set; }
        public long ItemClassId { get; set; }
        public long BranchId { get; set; }
    }
}
