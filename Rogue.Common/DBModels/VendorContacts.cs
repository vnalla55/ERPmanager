using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class VendorContacts
    {
        [Key]
        public Guid VendorContactId { get; set; }

        public long VendorId { get; set; }

        public string CompanyName { get; set; }

        public string Name { get; set; }

        public string JobTitle { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string IsContactPersonNotification { get; set; }


        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }
    }
}
