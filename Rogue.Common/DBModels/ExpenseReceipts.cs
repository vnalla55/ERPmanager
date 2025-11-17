using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ExpenseReceipts
    {
        [Key]
        public Guid ExpenseReceiptId { get; set; }

        public Guid ExpenseId { get; set; }

        public string FileName { get; set; }
        public string OriginalFileName { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
