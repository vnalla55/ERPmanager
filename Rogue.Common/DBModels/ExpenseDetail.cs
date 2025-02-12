using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class ExpenseDetail
    {
        [Key]
        public Guid ExpenseDetaiId { get; set; }

        public Guid ExpenseId { get; set; }

        public Guid? GlCodeId { get; set; }
        public string AccountRefValue { get; set; }
        public string AccountRefName { get; set; }

        public string Description { get; set; }

        public decimal? Amount { get; set; }

        public long? CustomerId { get; set; }

        public long? ItemClassId { get; set; }

        public string ClassRefName { get; set; }

        public string ClassRefValue { get; set; }

    }
}
