using System;
using Bogus;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Fluent builder for User entities with sensible defaults.
    /// Creates test users for authentication, employee, and supervisor testing.
    /// 
    /// Example:
    ///   var user = new UserBuilder()
    ///     .WithFirstName("John")
    ///     .WithEmailId("john@test.com")
    ///     .Build();
    /// </summary>
    public class UserBuilder
    {
        private readonly Faker _faker;
        private Guid _id = Guid.NewGuid();
        private string _firstName = "John";
        private string _lastName = "Doe";
        private string _userName = "john_doe";
        private string _emailId = "john@test.com";
        private string _password = "HashedPassword123!";
        private string _phoneNumber = "555-1234-5678";
        private int _status = 1; // Active
        private bool _isEnable = true;
        private long _branchLocationId = 1L;
        private decimal _billingRate = 50.00m;
        private decimal _billingRateOvertime = 75.00m;
        private decimal _yardRate = 35.00m;
        private decimal _payrollRate = 25.00m;
        private DateTime? _hireDate = DateTime.Now.AddYears(-2);
        private DateTime? _terminationDate = null;
        private bool _isDriver = false;
        private bool _isContractor = false;
        private bool _isEmailVerified = true;
        private int? _approvedStatus = 1;
        private Guid? _departmentId = null;
        private Guid? _supervisorId = null;
        private Guid _createdBy = Guid.NewGuid();

        public UserBuilder()
        {
            _faker = new Faker();
        }

        public UserBuilder WithId(Guid id)
        {
            _id = id;
            return this;
        }

        public UserBuilder WithFirstName(string firstName)
        {
            _firstName = firstName;
            return this;
        }

        public UserBuilder WithLastName(string lastName)
        {
            _lastName = lastName;
            return this;
        }

        public UserBuilder WithUserName(string userName)
        {
            _userName = userName;
            return this;
        }

        public UserBuilder WithEmailId(string emailId)
        {
            _emailId = emailId;
            return this;
        }

        public UserBuilder WithPassword(string password)
        {
            _password = password;
            return this;
        }

        public UserBuilder WithPhoneNumber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
            return this;
        }

        /// <summary>Set status code. 1=Active, 0=Inactive. Defaults to 1.</summary>
        public UserBuilder WithStatus(int status)
        {
            _status = status;
            return this;
        }

        public UserBuilder WithIsEnable(bool isEnable)
        {
            _isEnable = isEnable;
            return this;
        }

        public UserBuilder WithBranchLocationId(long branchLocationId)
        {
            _branchLocationId = branchLocationId;
            return this;
        }

        public UserBuilder WithBillingRate(decimal rate)
        {
            _billingRate = rate;
            return this;
        }

        public UserBuilder WithBillingRateOvertime(decimal rate)
        {
            _billingRateOvertime = rate;
            return this;
        }

        public UserBuilder WithYardRate(decimal rate)
        {
            _yardRate = rate;
            return this;
        }

        public UserBuilder WithPayrollRate(decimal rate)
        {
            _payrollRate = rate;
            return this;
        }

        public UserBuilder WithHireDate(DateTime? hireDate)
        {
            _hireDate = hireDate;
            return this;
        }

        public UserBuilder WithTerminationDate(DateTime? terminationDate)
        {
            _terminationDate = terminationDate;
            return this;
        }

        public UserBuilder WithIsDriver(bool isDriver)
        {
            _isDriver = isDriver;
            return this;
        }

        public UserBuilder WithIsContractor(bool isContractor)
        {
            _isContractor = isContractor;
            return this;
        }

        public UserBuilder WithIsEmailVerified(bool isVerified)
        {
            _isEmailVerified = isVerified;
            return this;
        }

        /// <summary>Set approval status. 1=Approved, 0=Pending, -1=Rejected.</summary>
        public UserBuilder WithApprovedStatus(int? status)
        {
            _approvedStatus = status;
            return this;
        }

        public UserBuilder WithDepartmentId(Guid? departmentId)
        {
            _departmentId = departmentId;
            return this;
        }

        public UserBuilder WithSupervisorId(Guid? supervisorId)
        {
            _supervisorId = supervisorId;
            return this;
        }

        public UserBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        public User Build()
        {
            if (string.IsNullOrWhiteSpace(_emailId))
                throw new InvalidOperationException("EmailId is required");

            if (_billingRate < 0)
                throw new InvalidOperationException("BillingRate cannot be negative");

            return new User
            {
                ID = _id,
                FirstName = _firstName,
                LastName = _lastName,
                UserName = _userName,
                EmailId = _emailId,
                Password = _password,
                PhoneNumber = _phoneNumber,
                Status = _status,
                IsEnable = _isEnable,
                BranchLocationId = _branchLocationId,
                BillingRate = _billingRate,
                BillingRateOvertime = _billingRateOvertime,
                YardRate = _yardRate,
                PayrollRate = _payrollRate,
                HireDate = _hireDate,
                TerminationDate = _terminationDate,
                IsDriver = _isDriver,
                IsContractor = _isContractor,
                IsEmailVerified = _isEmailVerified,
                ApprovedStatus = _approvedStatus,
                DepartmentId = _departmentId,
                SupervisorId = _supervisorId,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedDate = null,
                UpdatedBy = null,
                Note = string.Empty,
                TruckAssociated = "N",
                IsRehireable = "Y",
                Location = "Main",
                Address = "123 Main St",
                ZipCode = "12345",
                ProfilePhoto = null,
                QuickBookId = null,
                SyncToken = null
            };
        }
    }
}
