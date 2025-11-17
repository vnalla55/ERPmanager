using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class JobTicketItemCategoryToMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid JobTicketId { get; set; }

        public long ItemCategoryId { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
