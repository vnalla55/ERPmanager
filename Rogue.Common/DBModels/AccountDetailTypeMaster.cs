using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class AccountDetailTypeMaster
    {
        [Key]
        public Guid AccountDetailTypeId { get; set; }

        public string AccountDetailTypeName { get; set; }

        public Guid AccountTypeId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
    }
}
