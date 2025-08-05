using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class User
    {
        [Key]
        public Guid ID { get; set; }
        public Guid? MasterUserId { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string UserName { get; set; }
        public string ProfilePhoto { get; set; }

        public string EmailId { get; set; }

        public string PhoneNumber { get; set; }

        public string Password { get; set; }

        public Nullable<Guid> SupervisorId { get; set; }

        public string Address { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }

        public string ZipCode { get; set; }

        public Nullable<Guid> EmployeeTitleId { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal BillingRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BilingRateOvertime { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal YardRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PayrollRate { get; set; }

        public Nullable<DateTime> HireDate { get; set; }

        public Nullable<DateTime> TerminationDate { get; set; }

        public string IsRehireable { get; set; }

        public string Note { get; set; }

        public string TruckAssociated { get; set; }

        public string IsContractor { get; set; }

        public int Status { get; set; }

        public long BranchLocationId { get; set; }

        public Nullable<DateTime> LastLoginTime { get; set; }

        public string Location { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<Guid> DepartmentId { get; set; }

        public bool IsDriver { get; set; }

        public Nullable<int> ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public Nullable<DateTime> DateOfBirth { get; set; }

        public string SocialSecurityNo { get; set; }

        public string EmployeeID { get; set; }

        public string TicketBillingAccess { get; set; }

        public bool IsEmailVerified { get; set; }

        public bool IsEnable { get; set; }
        public Nullable<Guid> AssignedToId { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }
    }
}
