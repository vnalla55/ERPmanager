using Microsoft.AspNetCore.Http;
using System;

namespace Rogue.Common.Models
{
    public class ExpenseReceiptsViewModel
    {
        public Guid ExpenseReceiptId { get; set; }

        public Guid ExpenseId { get; set; }

        public string FileName { get; set; }

        public string Base64 { get; set; }

        public string FullPath { get; set; }

        public IFormFile ReceiptFile { get; set; }
    }
}
