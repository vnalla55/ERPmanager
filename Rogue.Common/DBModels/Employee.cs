using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class Employee
    {
        [Key]
        public Guid ID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public Guid? SupervisorId { get; set; }

        public string PhoneNumber { get; set; }

        public string EmailId { get; set; }

        public string Address { get; set; }

        public string ZipCode { get; set; }

        public string IsContractor { get; set; }

        public Guid? EmployeeTitleId { get; set; }

        public DateTime? HireDate { get; set; }

        public DateTime? TerminationDate { get; set; }

        public string IsRehireable { get; set; }

        public string Note { get; set; }

        public string TruckAssociated { get; set; }

        public string BranchLocationIds { get; set; }

        public string Location { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int? Status { get; set; }

        public string DepartmentIds { get; set; }

        public bool IsDriver { get; set; }

        public int? ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string SocialSecurityNo { get; set; }

        public string EmployeeID { get; set; }

        public string TicketBillingAccess { get; set; }

        public long? StateId { get; set; }

        public long? CountyId { get; set; }

        public long? CityId { get; set; }

        public Guid? AssignedToId { get; set; }

        public string ProfilePhoto { get; set; }

        public string QuickBookId { get; set; }

        public string SyncToken { get; set; }

    }
}
