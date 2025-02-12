using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class GetSendQuoteDetailViewModel
    {
        public Guid ProjectId { get; set; }

        public bool IsDefaultTemplate { get; set; }

        public string CustomerName { get; set; }

        public string ProjectNumber { get; set; }

        public string ProjectQuoteName { get; set; }

        public long CustomerId { get; set; }

        public string CustomerEmail { get; set; }

        public string QuoteDate { get; set; }

        public string StartingDate { get; set; }

        public string From { get; set; } //CurrentUserName

        public string Address { get; set; }

        public string CityName { get; set; }
        public string CountyName { get; set; }
        public string StateName { get; set; }
        public string ZipCode { get; set; }

        public string LeaseLocationName { get; set; }

        public int ApprovedStatus { get; set; }

        public decimal SubTotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; } //Subtotal+tax

        public List<BidClassGroupViewModel> BidClasses { get; set; } = new List<BidClassGroupViewModel>();

        public string CreatedByName { get; set; }
    }

    public class BidClassGroupViewModel
    {
        public Guid BidClassId { get; set; }
       
        public string BidClass { get; set; } // No+Name
        public int Qty { get; set; }
        public decimal Total { get; set; }

        public List<BidItemGroupModel> BidItems { get; set; } = new List<BidItemGroupModel>();

        public decimal SubTotal { get; set; }// Bid Items Total

        public decimal Tax { get; set; }
    }


    public class BidItemGroupModel
    {
        public Guid BidClassId { get; set; }
        public Guid BidItemId { get; set; }
        public string BidItem { get; set; } // No+Name
        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public decimal TotalTax { get; set; }
    }

    public class GetSendQuoteViewModel
    {
        public Guid ProjectId { get; set; }
        public string QuotePdfUrl { get; set; }
        public string CustomerEmail { get; set; }
    }
}
