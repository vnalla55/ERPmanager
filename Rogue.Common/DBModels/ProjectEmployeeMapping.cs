using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ProjectEmployeeMapping
    {
        [Key]
        public Guid MappingId { get; set; }

        public Guid ProjectId { get; set; }

        public Guid EmployeeId { get; set; }

        public bool IsUsed { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }



    }
}
