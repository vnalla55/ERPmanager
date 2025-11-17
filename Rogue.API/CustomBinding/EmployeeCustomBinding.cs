using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class EmployeeCustomBinding
    {
        public enum UserFields
        {
            FullName,
            FirstName,
            LastName,
            PhoneNumber,
            EmailId,
            LastLoginTime,
            StatusText,
            ApprovedStatus,
            EmployeeTitle,
            BranchName,
            Department,
            SupervisorName,
            TicketBillingAccess
        }

        public static IQueryable<EmployeesViewModel> ApplyFiltering(this IQueryable<EmployeesViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
        {
            if (filterDescriptors.Any())
            {
                foreach (var filterDescriptor in filterDescriptors)
                {
                    data = ApplyFilter(data, filterDescriptor);
                }
            }
            return data;
        }

        private static IQueryable<EmployeesViewModel> ApplyFilter(IQueryable<EmployeesViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            UserFields FilterEnum = (UserFields)Enum.Parse(typeof(UserFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case UserFields.StatusText:
                    string status = Convert.ToString(filterDescriptor.Value);
                    int userStatus = -1;
                    if (status == "0")
                        userStatus = 0;
                    else if (status == "1")
                        userStatus = 1;
                    else if (status == "2")
                        userStatus = 2;
                    else if (status == "3")
                        userStatus = 3;
                    if (userStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.Status == userStatus);
                                break;
                        }
                    break;
                case UserFields.FullName:
                    string fullName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && o.FullName.Contains(fullName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && !o.FullName.Contains(fullName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && Equals(o.FullName, fullName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && Equals(o.FullName, fullName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && o.FullName.StartsWith(fullName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FullName) && o.FullName.EndsWith(fullName) == true);
                            break;
                    }
                    break;
                case UserFields.FirstName:
                    string firstName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FirstName) && o.FirstName.Contains(firstName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FirstName) && !o.FirstName.Contains(firstName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FirstName) && Equals(o.FirstName, firstName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FirstName) && Equals(o.FirstName, firstName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FirstName) && o.FirstName.StartsWith(firstName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FirstName) && o.FirstName.EndsWith(firstName) == true);
                            break;
                    }
                    break;
                case UserFields.LastName:
                    string lastName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastName) && o.LastName.Contains(lastName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastName) && !o.LastName.Contains(lastName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastName) && Equals(o.LastName, lastName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastName) && Equals(o.LastName, lastName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastName) && o.LastName.StartsWith(lastName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LastName) && o.LastName.EndsWith(lastName) == true);
                            break;
                    }
                    break;
                case UserFields.PhoneNumber:
                    string phone = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.Contains(phone));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && !o.PhoneNumber.Contains(phone));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && Equals(o.PhoneNumber, phone) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && Equals(o.PhoneNumber, phone) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.StartsWith(phone) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.EndsWith(phone) == true);
                            break;
                    }
                    break;
                case UserFields.EmailId:
                    string email = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && o.EmailId.Contains(email));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && !o.EmailId.Contains(email));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && Equals(o.EmailId, email) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && Equals(o.EmailId, email) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && o.EmailId.StartsWith(email) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmailId) && o.EmailId.EndsWith(email) == true);
                            break;
                    }
                    break;
                case UserFields.EmployeeTitle:
                    string employeeTitle = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && o.EmployeeTitle.Contains(employeeTitle));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && !o.EmployeeTitle.Contains(employeeTitle));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && Equals(o.EmployeeTitle, employeeTitle) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && Equals(o.EmployeeTitle, employeeTitle) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && o.EmployeeTitle.StartsWith(employeeTitle) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && o.EmployeeTitle.EndsWith(employeeTitle) == true);
                            break;
                    }
                    break;
                case UserFields.BranchName:
                    string branchName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.Contains(branchName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && !o.BranchName.Contains(branchName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && Equals(o.BranchName, branchName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && Equals(o.BranchName, branchName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.StartsWith(branchName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.EndsWith(branchName) == true);
                            break;
                    }
                    break;
                case UserFields.Department:
                    string department = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Department) && o.Department.Contains(department));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Department) && !o.Department.Contains(department));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Department) && Equals(o.Department, department) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Department) && Equals(o.Department, department) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Department) && o.Department.StartsWith(department) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Department) && o.Department.EndsWith(department) == true);
                            break;
                    }
                    break;
                case UserFields.SupervisorName:
                    string supervisorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && !o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.StartsWith(supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.EndsWith(supervisorName) == true);
                            break;
                    }
                    break;
                case UserFields.TicketBillingAccess:
                    string ticketBillingAccess = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TicketBillingAccess) && o.TicketBillingAccess.Contains(ticketBillingAccess));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TicketBillingAccess) && !o.TicketBillingAccess.Contains(ticketBillingAccess));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TicketBillingAccess) && Equals(o.TicketBillingAccess, ticketBillingAccess) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TicketBillingAccess) && Equals(o.TicketBillingAccess, ticketBillingAccess) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TicketBillingAccess) && o.TicketBillingAccess.StartsWith(ticketBillingAccess) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TicketBillingAccess) && o.TicketBillingAccess.EndsWith(ticketBillingAccess) == true);
                            break;
                    }
                    break;
                case UserFields.ApprovedStatus:
                    int approvedstatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int itemCodeStatus = -1;
                    itemCodeStatus = approvedstatus;
                    if (itemCodeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedstatus);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<EmployeesViewModel> ApplyPaging(this IQueryable<EmployeesViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<EmployeesViewModel> ApplySorting(this IQueryable<EmployeesViewModel> data, IList<SortDescriptorModel> sortDescriptors)
        {
            if (sortDescriptors.Any())
            {
                foreach (SortDescriptorModel sortDescriptor in sortDescriptors)
                {
                    data = AddSortExpression(data, sortDescriptor.Direction, sortDescriptor.Field);
                }
            }
            return data;
        }

        private static IQueryable<EmployeesViewModel> AddSortExpression(IQueryable<EmployeesViewModel> data, int sortDirection, string memberName)
        {
            UserFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case UserFields.FullName:
                        data = data.OrderBy(order => order.FullName);
                        break;
                    case UserFields.FirstName:
                        data = data.OrderBy(order => order.FirstName);
                        break;
                    case UserFields.LastName:
                        data = data.OrderBy(order => order.LastName);
                        break;
                    case UserFields.PhoneNumber:
                        data = data.OrderBy(order => order.PhoneNumber);
                        break;
                    case UserFields.EmailId:
                        data = data.OrderBy(order => order.EmailId);
                        break;
                    case UserFields.EmployeeTitle:
                        data = data.OrderBy(order => order.EmployeeTitle);
                        break;
                    case UserFields.BranchName:
                        data = data.OrderBy(order => order.BranchName);
                        break;
                    case UserFields.Department:
                        data = data.OrderBy(order => order.Department);
                        break;
                    case UserFields.SupervisorName:
                        data = data.OrderBy(order => order.SupervisorName);
                        break;
                    case UserFields.TicketBillingAccess:
                        data = data.OrderBy(order => order.TicketBillingAccess);
                        break;
                    case UserFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case UserFields.FullName:
                        data = data.OrderByDescending(order => order.FullName);
                        break;
                    case UserFields.FirstName:
                        data = data.OrderByDescending(order => order.FirstName);
                        break;
                    case UserFields.LastName:
                        data = data.OrderByDescending(order => order.LastName);
                        break;
                    case UserFields.PhoneNumber:
                        data = data.OrderByDescending(order => order.PhoneNumber);
                        break;
                    case UserFields.EmailId:
                        data = data.OrderByDescending(order => order.EmailId);
                        break;
                    case UserFields.EmployeeTitle:
                        data = data.OrderByDescending(order => order.EmployeeTitle);
                        break;
                    case UserFields.BranchName:
                        data = data.OrderByDescending(order => order.BranchName);
                        break;
                    case UserFields.Department:
                        data = data.OrderByDescending(order => order.Department);
                        break;
                    case UserFields.SupervisorName:
                        data = data.OrderByDescending(order => order.SupervisorName);
                        break;
                    case UserFields.TicketBillingAccess:
                        data = data.OrderByDescending(order => order.TicketBillingAccess);
                        break;
                    case UserFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static UserFields GetFieldEnum(string FieldValue)
        {
            return (UserFields)Enum.Parse(typeof(UserFields), FieldValue);
        }
    }
}
