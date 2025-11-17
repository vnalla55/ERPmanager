using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class GetQuoteCustomerApprovalInfoViewModel
    {
        public Guid ProjectId { get; set; }
        public decimal QuoteTotal { get; set; }
        public string ProjectNumber { get; set; }
        public string ProjectName { get; set; }
        public string QuotePdfUrl { get; set; }
        public int CustomerApprovedStatus { get; set; }

        public CompanyDataViewModel CompanyData { get; set; }
    }
}
