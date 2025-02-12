using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class QuoteFormatViewModel
    {
        public Guid ProjectId { get; set; }
        public bool IsSubTotalOnly { get; set; }
        public string CustomerName { get; set; } //TO

        public string CustomerRelativeName { get; set; } //Attn

        public string ProjectName { get; set; } //RE

        public string CreatedDate { get; set; } //CurrentDate

        public string StartingDate { get; set; } //Plans Dated

        public string From { get; set; } //CurrentUserName

        public string Phone { get; set; }
        public string Email { get; set; }

        public string AddendumReceived { get; set; } //None -Default Text fields value not known

        public string AcceptedBy { get; set; }

        public string CustomerReceiveDate { get; set; }

        public List<BidClassGroupModel> BidClasses { get; set; }

        public decimal Total { get; set; }

        public QuoteFormatViewModel()
        {
            BidClasses = new List<BidClassGroupModel>();
        }
    }

    public class BidClassGroupModel
    {
        public string BidClassName { get; set; }

        public List<ProjectBidItemListViewModel> BidItems { get; set; }

        public decimal SubTotal { get; set; }

        public BidClassGroupModel()
        {
            BidItems = new List<ProjectBidItemListViewModel>();
        }
    }

    public class GetBidClassGroupDetailViewModel
    {
        public string BidClassName { get; set; }

        public Guid BidClassId { get; set; }

        public Decimal SubTotal { get; set; }
    }


}
