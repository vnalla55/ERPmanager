using System;

namespace Rogue.Common.DBModels
{
    public class UserTenantDetails
    {
        public Guid Id { get; set; }
        public Guid UserTenantId { get; set; }

        public Guid? SupervisorId { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string IsContractor { get; set; }
        public Guid? EmployeeTitleId { get; set; }
        public decimal? BillingRate { get; set; }
        public decimal? BilingRateOvertime { get; set; }
        public decimal? YardRate { get; set; }
        public decimal? PayrollRate { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string IsRehireable { get; set; }
        public string Note { get; set; }
        public string TruckAssociated { get; set; }
        public long? BranchLocationId { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public string Location { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? Status { get; set; }
        public Guid? DepartmentId { get; set; }
        public bool? IsDriver { get; set; }
        public int? ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string SocialSecurityNo { get; set; }
        public string EmployeeID { get; set; }
        public string TicketBillingAccess { get; set; }
        public bool? IsEmailVerified { get; set; }
        public bool? IsEnable { get; set; }
        public long? StateId { get; set; }
        public long? CountyId { get; set; }
        public long? CityId { get; set; }
        public Guid? AssignedToId { get; set; }
        public string ProfilePhoto { get; set; }
        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }

        public UserTenant UserTenant { get; set; }
    }
}
