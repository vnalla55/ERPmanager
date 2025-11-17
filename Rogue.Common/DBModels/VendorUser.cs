using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class VendorUser
    {
        [Key]
        public Guid Id { get; set; }

        public long VendorId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Password { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        //public string City { get; set; }

        //public string State  { get; set; }

        public string ZipCode { get; set; }

        //public string Country { get; set; }

        public long CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<long> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }

    }
}
