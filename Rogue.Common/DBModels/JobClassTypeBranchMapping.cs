using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobClassTypeBranchMapping
    {
        [Key]
        public long Id { get; set; }
        public Guid JobClassTypeId { get; set; }
        public long BranchId { get; set; }
    }
}
