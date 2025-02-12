using System;

namespace Rogue.Common.Models
{
    public class StateAgencyTaxRecordPaymentViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public Guid StateAgencyId { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public string Note { get; set; }
        public string Period { get; set; }
    }

}
