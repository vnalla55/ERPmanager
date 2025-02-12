using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class DocumentTypeMaster
    {
        [Key]
        public Guid Id { get; set; }

        public string DocumentTypeName { get; set; }

        public Nullable<Guid> DocumentLocationId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
