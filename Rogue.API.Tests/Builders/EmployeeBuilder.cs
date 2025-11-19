using System;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Fluent builder for Employee entities with sensible defaults.
    /// Creates test employees with support for contractors, drivers, and supervisor relationships.
    /// 
    /// Example:
    ///   var employee = new EmployeeBuilder()
    ///     .WithFirstName("Jane")
    ///     .WithEmailId("jane.smith@company.com")
    ///     .WithIsDriver(true)
    ///     .Build();
    /// </summary>
    public class EmployeeBuilder
    {
        private Guid _id = Guid.NewGuid();
        private string _firstName = "John";
        private string _lastName = "Smith";
        private Guid? _supervisorId = null;
        private string _phoneNumber = "555-1234-5678";
        private string _emailId = "john@test.com";
        private string _address = "123 Main St";
        private string _zipCode = "12345";
        private string _isContractor = "N";
        private Guid? _employeeTitleId = Guid.NewGuid();
        private DateTime? _hireDate = DateTime.Now.AddYears(-2);
        private DateTime? _terminationDate = null;
        private string _isRehireable = "Y";
        private string _note = string.Empty;
        private string _truckAssociated = "N";
        private string _branchLocationIds = "1";
        private string _location = "Main";
        private Guid _createdBy = Guid.NewGuid();
        private int? _status = 1; // Active
        private string _departmentIds = string.Empty;
        private bool _isDriver = false;
        private int? _approvedStatus = 1; // Approved
        private string _approvedBy = null;
        private string _rejectReason = null;
        private DateTime? _dateOfBirth = null;
        private string _socialSecurityNo = null;
        private string _employeeId = "EMP-001";
        private string _ticketBillingAccess = "Y";
        private long? _stateId = null;
        private long? _countyId = null;
        private long? _cityId = null;
        private Guid? _assignedToId = null;
        private string _profilePhoto = null;
        private string _quickBookId = null;
        private string _syncToken = null;

        public EmployeeBuilder()
        {
        }

        public EmployeeBuilder WithId(Guid id)
        {
            _id = id;
            return this;
        }

        public EmployeeBuilder WithFirstName(string firstName)
        {
            _firstName = firstName;
            return this;
        }

        public EmployeeBuilder WithLastName(string lastName)
        {
            _lastName = lastName;
            return this;
        }

        public EmployeeBuilder WithSupervisorId(Guid? supervisorId)
        {
            _supervisorId = supervisorId;
            return this;
        }

        public EmployeeBuilder WithPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        public EmployeeBuilder WithEmailId(string emailId)
        {
            _emailId = emailId;
            return this;
        }

        public EmployeeBuilder WithAddress(string address)
        {
            _address = address;
            return this;
        }

        public EmployeeBuilder WithZipCode(string zipCode)
        {
            _zipCode = zipCode;
            return this;
        }

        /// <summary>Set contractor status. "Y" or "N". Defaults to "N".</summary>
        public EmployeeBuilder WithIsContractor(bool isContractor)
        {
            _isContractor = isContractor ? "Y" : "N";
            return this;
        }

        /// <summary>Set contractor status with string value.</summary>
        public EmployeeBuilder WithIsContractorString(string isContractor)
        {
            _isContractor = isContractor;
            return this;
        }

        public EmployeeBuilder WithEmployeeTitleId(Guid? employeeTitleId)
        {
            _employeeTitleId = employeeTitleId;
            return this;
        }

        public EmployeeBuilder WithHireDate(DateTime? hireDate)
        {
            _hireDate = hireDate;
            return this;
        }

        public EmployeeBuilder WithTerminationDate(DateTime? terminationDate)
        {
            _terminationDate = terminationDate;
            return this;
        }

        /// <summary>Set rehireable status. "Y" or "N". Defaults to "Y".</summary>
        public EmployeeBuilder WithIsRehireable(bool isRehireable)
        {
            _isRehireable = isRehireable ? "Y" : "N";
            return this;
        }

        public EmployeeBuilder WithNote(string note)
        {
            _note = note;
            return this;
        }

        /// <summary>Set truck association. "Y" or "N". Defaults to "N".</summary>
        public EmployeeBuilder WithTruckAssociated(bool truckAssociated)
        {
            _truckAssociated = truckAssociated ? "Y" : "N";
            return this;
        }

        /// <summary>Set comma-separated branch location IDs. Defaults to "1".</summary>
        public EmployeeBuilder WithBranchLocationIds(string branchLocationIds)
        {
            _branchLocationIds = branchLocationIds;
            return this;
        }

        public EmployeeBuilder WithLocation(string location)
        {
            _location = location;
            return this;
        }

        public EmployeeBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        /// <summary>Set status. 1=Active, 0=Inactive. Defaults to 1.</summary>
        public EmployeeBuilder WithStatus(int? status)
        {
            _status = status;
            return this;
        }

        /// <summary>Set comma-separated department IDs.</summary>
        public EmployeeBuilder WithDepartmentIds(string departmentIds)
        {
            _departmentIds = departmentIds;
            return this;
        }

        public EmployeeBuilder WithIsDriver(bool isDriver)
        {
            _isDriver = isDriver;
            return this;
        }

        /// <summary>Set approval status. 1=Approved, 0=Pending, -1=Rejected. Defaults to 1.</summary>
        public EmployeeBuilder WithApprovedStatus(int? status)
        {
            _approvedStatus = status;
            return this;
        }

        public EmployeeBuilder WithApprovedBy(string approvedBy)
        {
            _approvedBy = approvedBy;
            return this;
        }

        public EmployeeBuilder WithRejectReason(string rejectReason)
        {
            _rejectReason = rejectReason;
            return this;
        }

        public EmployeeBuilder WithDateOfBirth(DateTime? dateOfBirth)
        {
            _dateOfBirth = dateOfBirth;
            return this;
        }

        public EmployeeBuilder WithSocialSecurityNo(string ssn)
        {
            _socialSecurityNo = ssn;
            return this;
        }

        public EmployeeBuilder WithEmployeeId(string employeeId)
        {
            _employeeId = employeeId;
            return this;
        }

        /// <summary>Set ticket billing access. "Y" or "N". Defaults to "Y".</summary>
        public EmployeeBuilder WithTicketBillingAccess(bool hasAccess)
        {
            _ticketBillingAccess = hasAccess ? "Y" : "N";
            return this;
        }

        public EmployeeBuilder WithStateId(long? stateId)
        {
            _stateId = stateId;
            return this;
        }

        public EmployeeBuilder WithCountyId(long? countyId)
        {
            _countyId = countyId;
            return this;
        }

        public EmployeeBuilder WithCityId(long? cityId)
        {
            _cityId = cityId;
            return this;
        }

        public EmployeeBuilder WithAssignedToId(Guid? assignedToId)
        {
            _assignedToId = assignedToId;
            return this;
        }

        public EmployeeBuilder WithProfilePhoto(string profilePhoto)
        {
            _profilePhoto = profilePhoto;
            return this;
        }

        public EmployeeBuilder WithQuickBookId(string quickBookId)
        {
            _quickBookId = quickBookId;
            return this;
        }

        public EmployeeBuilder WithSyncToken(string syncToken)
        {
            _syncToken = syncToken;
            return this;
        }

        /// <summary>Create a contractor employee. Sets IsContractor="Y".</summary>
        public EmployeeBuilder AsContractor()
        {
            _isContractor = "Y";
            return this;
        }

        /// <summary>Create an active employee. Sets Status=1, TerminationDate=null.</summary>
        public EmployeeBuilder AsActive()
        {
            _status = 1;
            _terminationDate = null;
            return this;
        }

        /// <summary>Create an inactive employee. Sets Status=0.</summary>
        public EmployeeBuilder AsInactive()
        {
            _status = 0;
            return this;
        }

        /// <summary>Create a terminated employee. Sets TerminationDate to today.</summary>
        public EmployeeBuilder AsTerminated()
        {
            _status = 0;
            _terminationDate = DateTime.Now;
            return this;
        }

        public Employee Build()
        {
            if (string.IsNullOrWhiteSpace(_firstName))
                throw new InvalidOperationException("FirstName is required");

            if (string.IsNullOrWhiteSpace(_emailId))
                throw new InvalidOperationException("EmailId is required");

            return new Employee
            {
                ID = _id,
                FirstName = _firstName,
                LastName = _lastName,
                SupervisorId = _supervisorId,
                PhoneNumber = _phoneNumber,
                EmailId = _emailId,
                Address = _address,
                ZipCode = _zipCode,
                IsContractor = _isContractor,
                EmployeeTitleId = _employeeTitleId,
                HireDate = _hireDate,
                TerminationDate = _terminationDate,
                IsRehireable = _isRehireable,
                Note = _note,
                TruckAssociated = _truckAssociated,
                BranchLocationIds = _branchLocationIds,
                Location = _location,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedBy = null,
                UpdatedDate = null,
                Status = _status,
                DepartmentIds = _departmentIds,
                IsDriver = _isDriver,
                ApprovedStatus = _approvedStatus,
                ApprovedBy = _approvedBy,
                RejectReason = _rejectReason,
                DateOfBirth = _dateOfBirth,
                SocialSecurityNo = _socialSecurityNo,
                EmployeeID = _employeeId,
                TicketBillingAccess = _ticketBillingAccess,
                StateId = _stateId,
                CountyId = _countyId,
                CityId = _cityId,
                AssignedToId = _assignedToId,
                ProfilePhoto = _profilePhoto,
                QuickBookId = _quickBookId,
                SyncToken = _syncToken
            };
        }
    }
}
