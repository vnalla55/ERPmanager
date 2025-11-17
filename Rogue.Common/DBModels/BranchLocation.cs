using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BranchLocation
    {
        [Key]
        public long BranchId { get; set; }

        public string BranchLocationName { get; set; }

        //public Nullable<Guid> BranchAdminId { get; set; }

        public string Address { get; set; }

        public Nullable<long> StateId { get; set; }

        public Nullable<long> CountyId { get; set; }

        public Nullable<long> CityId { get; set; }

        public string ZipCode { get; set; }

        public string Note { get; set; }

        public Nullable<long> DefaultCurrencyId { get; set; }

        public string TimezoneId { get; set; }

        public string PhoneNumber { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public string BillComId { get; set; }

        public int Status { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }

    }
}
