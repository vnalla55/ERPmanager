using System;

namespace Rogue.Common.Models
{
    public class QuoteOptionsViewModel
    {
        public Guid ProjectId { get; set; }
        public bool IsSubTotalOnly { get; set; }
        public byte[] PdfFileBytes { get; set; }
    }
    public class ChangeOrderQuoteOptionsViewModel
    {
        public Guid ChangeOrderId { get; set; }
        public bool IsSubTotalOnly { get; set; }
        public byte[] PdfFileBytes { get; set; }
    }
}
