using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ChangeOrderQuoteFormatViewModel
    {
        public Guid ProjectId { get; set; }
        public Guid ChangeOrderId { get; set; }
        public bool IsSubTotalOnly { get; set; }
        public string CustomerName { get; set; } //TO
        public string CustomerRelativeName { get; set; } //Attn
        public string ChangeOrderName { get; set; } //RE
        public string CreatedDate { get; set; } //CurrentDate
        public string StartingDate { get; set; } //Plans Dated
        public string From { get; set; } //CurrentUserName
        public string Phone { get; set; }
        public string Email { get; set; }
        public string AddendumReceived { get; set; } //None -Default Text fields value not known
        public string AcceptedBy { get; set; }
        public string CustomerReceiveDate { get; set; }
        public List<ChangeOrderBidClassGroupModel> BidClasses { get; set; }
        public decimal Total { get; set; }
        public ChangeOrderQuoteFormatViewModel()
        {
            BidClasses = new List<ChangeOrderBidClassGroupModel>();
        }
    }
    public class ChangeOrderBidClassGroupModel
    {
        public string BidClassName { get; set; }
        public List<ChangeOrderRequestBidItemListViewModel> BidItems { get; set; }
        public decimal SubTotal { get; set; }
        public ChangeOrderBidClassGroupModel()
        {
            BidItems = new List<ChangeOrderRequestBidItemListViewModel>();
        }
    }
}
