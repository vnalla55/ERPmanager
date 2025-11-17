using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class Company
    {
        [Key]
        public long CompanyId { get; set; }

        public string CompanyName { get; set; }

        public string Address { get; set; }

        public string PhoneNo { get; set; }

        public string Email { get; set; }

        public string Website { get; set; }

        public string LogoImageUrl { get; set; }
        public Nullable<long> StateId { get; set; }

        public Nullable<long> CountyId { get; set; }

        public Nullable<long> CityId { get; set; }

        public string ZipCode { get; set; }
        public string Industry { get; set; }

    }
}
