using Rogue.Common.Enums;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class StateAgencyTaxReportsViewModel : BaseViewModel
    {
        public Guid StateAgencyId { get; set; }
        public string StateAgency { get; set; }
        public string Period { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public string TaxStatus { get; set; }
        public List<EnumModel> FilterTaxStatus { get; set; }
        public int FilterTaxStatusId { set; get; }
        public List<EnumModel> TaxPeriod { get; set; }
        public int TaxPeriodId { set; get; }

        public StateAgencyTaxReportsViewModel()
        {
            FilterTaxStatus = new List<EnumModel>();
            TaxPeriod = new List<EnumModel>();
        }
    }

    public class StateAgencyTaxReportsModelData
    {
        public List<StateAgencyTaxReportsViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
