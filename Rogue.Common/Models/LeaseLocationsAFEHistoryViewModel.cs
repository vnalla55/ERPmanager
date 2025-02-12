using System;

namespace Rogue.Common.Models
{
    public class LeaseLocationsAFEHistoryViewModel
    {
        public long Id { get; set; }

        public Nullable<Guid> LeaseLocationId { get; set; }

        public string AFENumber { get; set; }

        public Nullable<Guid> BillingTypeId { get; set; }

        public string BillingTypeName { get; set; }

        public Nullable<DateTime> StartingDate { get; set; }
        public string StaringDates
        {
            get
            {
                if (StartingDate.HasValue)
                {
                    return StartingDate.Value.ToString("MM/dd/yyyy");
                }
                return "";
            }
        }

        public Nullable<DateTime> EndingDate { get; set; }
        public string EndingDates
        {
            get
            {
                if (EndingDate.HasValue)
                {
                    return EndingDate.Value.ToString("MM/dd/yyyy");
                }
                return "";
            }
        }

        public Nullable<Guid> SubmittedById { get; set; }

        public string SubmittedByName { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }
        public string UpdatedDates
        {
            get
            {
                if (UpdatedDate.HasValue)
                {
                    return UpdatedDate.Value.ToString("MM/dd/yyyy");
                }
                return "";
            }
        }

        public decimal TotalBilledout { get; set; }
    }
}
