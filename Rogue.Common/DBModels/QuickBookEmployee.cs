using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class QuickBookEmployee
    {
        [Key]
        public Guid EmployeeId { get; set; }

        public string QuickBooksEmployeeId { get; set; }

        public string DisplayName { get; set; }

        public string GivenName { get; set; }

        public string MiddleName { get; set; }

        public string FamilyName { get; set; }

        public string Suffix { get; set; }

        public string Title { get; set; }

        public string SSN { get; set; }

        public DateTime? BirthDate { get; set; }

        public string Gender { get; set; }

        public DateTime? HireDate { get; set; }

        public DateTime? ReleasedDate { get; set; }

        public bool Active { get; set; }

        public string PrimaryPhone { get; set; }

        public string MobilePhone { get; set; }

        public string Email { get; set; }

        public string AddressLine1 { get; set; }

        public string AddressLine2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PostalCode { get; set; }

        public string Country { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
        public string SyncToken { get; set; }
    }
}
