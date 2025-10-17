using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Rogue.Common.Models
{
    public class EmployeesViewModel : BaseViewModel
    {
        public Guid ID { get; set; }

        public string strid
        {
            get
            {
                if (ID != null)
                    return ID.ToString();
                else
                    return string.Empty;
            }
        }

        [Required(ErrorMessage = "This field is required.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string LastName { get; set; }

        public string UserName { get; set; }
        public string ProfilePhoto { get; set; }

        [Required(ErrorMessage = "This field is required.")]

        public string EmailId { get; set; }

        public string PhoneNumber { get; set; }

        public string Password { get; set; }

        [Required(ErrorMessage = "This field is required.")]

        public Nullable<Guid> SupervisorId { get; set; }
        public string SupervisorName { get; set; }
        public string BillingAccess { get; set; }
        public string Address { get; set; }

        public string ZipCode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public Nullable<Guid> EmployeeTitleId { get; set; }

        public Nullable<Guid> AssignedToId { get; set; }
        public List<string> AssignedToList { get; set; }

        public string AssignedToNames
        {
            get
            {
                if (AssignedToList != null)
                    return string.Join("#", AssignedToList);
                else
                    return string.Empty;
            }
        }

        public decimal BillingRate { get; set; }

        public decimal BilingRateOvertime { get; set; }

        public decimal YardRate { get; set; }

        public decimal PayrollRate { get; set; }

        public Nullable<DateTime> HireDate { get; set; }

        public Nullable<DateTime> TerminationDate { get; set; }

        public string IsRehireable { get; set; }

        public string Note { get; set; }

        public string TruckAssociated { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string IsContractor { get; set; }

        public string BranchName { get; set; }

        public Nullable<DateTime> LastLoginTime { get; set; }



        public string StrLastLogInTime
        {
            get
            {
                if (LastLoginTime != null)
                    return LastLoginTime.Value.ToString(("MMM dd, yyyy hh:mm tt"));
                else
                    return string.Empty;
            }
        }

        public string Location { get; set; }

        public List<string> userRoles { get; set; }
        [MinLength(1, ErrorMessage = "This field is required.")]
        public List<Guid> AsignedToIds { get; set; }

        public bool IsEnable { get; set; }
        public string FullName
        {
            get; set;
        }
        public string EmployeeTitle { get; set; }

        public List<SelectListItem> Roles { get; set; }

        public List<SelectListItem> ListOfAsset { get; set; }


        public List<SelectListItem> ListOfStatus { get; set; }
        
        public List<SelectListItem> ListOfAssignedTo { get; set; }
       
        public List<SelectListItem> ListOfEmployeeTitles { get; set; }
        public List<SelectListItem> ListOfSupervisor { get; set; }
        
        public List<SelectListItem> ListOfBranchLocation { get; set; }
        public List<SelectListItem> ListOfDepartment { get; set; }
        public List<SelectListItem> ListOfEmployeeType { get; set; }

        public List<SelectListItem> ListOfTicketBillingAccess { get; set; }
        [MinLength(1, ErrorMessage = "This field is required.")]
        public List<long> BranchLocationIds { get; set; }
        public string StatusText
        {
            get
            {
                if (Status == (int)StatusEnum.Active)
                    return "Active";
                else if (Status == (int)StatusEnum.InActive)
                    return "InActive";
                else
                    return "";
            }
        }

        public long RoleId { get; set; }

        public string RoleIds
        {
            get
            {
                if (userRoles != null)
                    return string.Join(",", userRoles);
                else
                    return string.Empty;
            }
        }

        public long AssetId { get; set; }

        public string AssetIds { get; set; }
        [MinLength(1, ErrorMessage = "This field is required.")]
        public List<Guid> DepartmentIds { get; set; }
        public string Department { get; set; }
        public bool IsShowSaveButton { get; set; }

        public List<long> RoleMappingIds { get; set; }

        public bool IsDriver { get; set; }


        public Nullable<int> ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == null)
                    return string.Empty;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public Nullable<DateTime> DateOfBirth { get; set; }

        public string SocialSecurityNo { get; set; }

        public string EmployeeID { get; set; }

        public string TicketBillingAccess { get; set; }

        public bool IsEmailVerified { get; set; }

        public List<string> FleetCategoryAssignAssetIds { get; set; }

        public List<SelectListItem> ListOfFleetAsset { get; set; }

        public List<UserRoleMappingViewModel> UserRoleMappings { get; set; }

        public List<UserCertificateMappingViewModel> UserCertificatesMappings { get; set; }

        public List<UserHistoryViewModel> UserHistoryViewModels { get; set; }

        public List<UserThirdPartyCredentialViewModel> UserThirdPartyCredentials { get; set; }


        public List<UserAssetViewModel> UserAssetViewModels { get; set; }

        public List<EmployeePerformanceListViewModel> EmployeePerformances { get; set; }

        [IgnoreDataMember]
        public string IsViewOnly { get; set; }


        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }
        public List<SelectListItem> ListOfState { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }

        public List<MenuItemPermissions> MenuPermissions { get; set; }

        // User Payroll Model
        public Nullable<Guid> PayScheduleId { get; set; }
        public string PayScheduleType { get; set; }
        //public DateTime EffectiveDate { get; set; }
        //public int StartWeekDay { get; set; }
        public int RegularPayType { get; set; }

        //public int PayType { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public Nullable<decimal> NoOfHoursWeek { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public Nullable<decimal> NoOfHoursDay { get; set; }

        //public int SalaryPayType { get; set; }
        //public int HourlyPayType { get; set; }
        //public int DayRatePayType { get; set; }
        //public int HourlyContractPayType { get; set; }

        //public decimal RegularPayRate { get; set; }
        public Nullable<decimal> SalaryPayRate { get; set; }
        public Nullable<decimal> SalaryPayRateHiden { get; set; }
        public Nullable<decimal> HourlyPayRateHiden { get; set; }
        public Nullable<decimal> DayRatePayRateHiden { get; set; }
        public Nullable<decimal> HourlyPayRate { get; set; }
        public Nullable<decimal> DayRatePayRate { get; set; }
        public Nullable<decimal> HourlyContractPayRate { get; set; }
        public Nullable<decimal> HourlyContractPayRateHiden { get; set; }
        public decimal OTRate { get; set; }
        public decimal SupplementalWagesPayRate { get; set; }
        public bool IsCommission { get; set; }
        public bool IsBonus { get; set; }
        public List<SelectListItem> PayScheduleTypes { get; set; }
        //public List<EnumModel> StartWeekDayList { get; set; }
        public List<UserTransferHistoryViewModel> UserTransferHistoryViewModels { get; set; }
        public List<UserPayRaiseHistoryViewModel> UserPayRaiseHistoryViewModels { get; set; }
        //public List<UserCommisionBonusViewModel> UserCommisionBonusModel { get; set; }
        public List<UserPTOVacationViewModel> UserPTOVacationModel { get; set; }
        public List<SelectListItem> ListOfItem { get; set; }
        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<Guid> AssignAssetsIds { get; set; } = new List<Guid>();

        //public string CompanyProfile { get; set; }
        public string AppConfigLogo { get; set; }
        public AppConfigThemeColorModel AppConfigThemeColor { get; set; }
        public List<UserDetail> UserDetails { get; set; }
        public List<AssignedUserDetail> AssignedUserDetails { get; set; }

        public EmployeesViewModel()
        {
            FleetCategoryAssignAssetIds = new List<string>();
            ListOfFleetAsset = new List<SelectListItem>();
            UserRoleMappings = new List<UserRoleMappingViewModel>();
            UserCertificatesMappings = new List<UserCertificateMappingViewModel>();
            UserHistoryViewModels = new List<UserHistoryViewModel>();
            UserThirdPartyCredentials = new List<UserThirdPartyCredentialViewModel>();
            UserAssetViewModels = new List<UserAssetViewModel>();
            Roles = new List<SelectListItem>();
            ListOfAsset = new List<SelectListItem>();
            ListOfStatus = new List<SelectListItem>();
            ListOfAssignedTo = new List<SelectListItem>();
            ListOfEmployeeTitles = new List<SelectListItem>();
            ListOfSupervisor = new List<SelectListItem>();
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfDepartment = new List<SelectListItem>();
            EmployeePerformances = new List<EmployeePerformanceListViewModel>();
            ListOfState = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();
            MenuPermissions = new List<MenuItemPermissions>();
            UserPayRaiseHistoryViewModels = new List<UserPayRaiseHistoryViewModel>();
            UserTransferHistoryViewModels = new List<UserTransferHistoryViewModel>();
            PayScheduleTypes = new List<SelectListItem>();
            //StartWeekDayList = new List<EnumModel>();
            //UserCommisionBonusModel = new List<UserCommisionBonusViewModel>();
            UserPTOVacationModel = new List<UserPTOVacationViewModel>();
            ListOfItem = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            AppConfigThemeColor= new AppConfigThemeColorModel();
            UserDetails = new List<UserDetail>();
            AssignedUserDetails = new List<AssignedUserDetail>();
            BranchLocationIds = new List<long>();
        }
    }

    public class UserDetail
    {
        public string FullName { get; set; }
        public string Role { get; set; }
        public string PhoneNumber { get; set; }
        public string AccountStatus { get; set; }
    }

    public class AssignedUserDetail
    {
        public string FullName { get; set; }
        public string EmployeeTitle { get; set; }
        public string Email { get; set; }
        public string SupervisorName { get; set; }
    }

    public class EmployeesModelData
    {
        public List<EmployeesViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
