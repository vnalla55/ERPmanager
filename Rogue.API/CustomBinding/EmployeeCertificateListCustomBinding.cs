using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class EmployeeCertificateListCustomBinding
    {
        public enum EmployeeCertificateListFields
        {
            EmployeeName,
            EmployeeTitleName,
            IssueDate,
            ExpirationDate,
            BranchLocationName,
            DepartmentName,
            DisplayName,

        }

        public static IQueryable<EmployeeCertificateListViewModel> ApplyFiltering(this IQueryable<EmployeeCertificateListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<EmployeeCertificateListViewModel> ApplyFilter(IQueryable<EmployeeCertificateListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            EmployeeCertificateListFields FilterEnum = (EmployeeCertificateListFields)Enum.Parse(typeof(EmployeeCertificateListFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case EmployeeCertificateListFields.IssueDate:
                    DateTime Date = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.IssueDate.HasValue && Equals(o.IssueDate.Value.Date, Date.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.IssueDate.HasValue && Equals(o.IssueDate.Value.Date, Date.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.IssueDate.HasValue && o.IssueDate.Value.Date > Date.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.IssueDate.HasValue && o.IssueDate.Value.Date >= Date.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.IssueDate.HasValue && o.IssueDate.Value.Date < Date.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.IssueDate.HasValue && o.IssueDate.Value.Date <= Date.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.IssueDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.IssueDate.HasValue);
                            break;
                    }
                    break;
                case EmployeeCertificateListFields.ExpirationDate:
                    DateTime expirationDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ExpirationDate.Date, expirationDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ExpirationDate.Date, expirationDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ExpirationDate.Date > expirationDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ExpirationDate.Date >= expirationDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ExpirationDate.Date < expirationDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ExpirationDate.Date <= expirationDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ExpirationDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ExpirationDate != null);
                            break;
                    }
                    break;
                case EmployeeCertificateListFields.EmployeeName:
                    string employeeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.Contains(employeeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && !o.EmployeeName.Contains(employeeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, employeeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, employeeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.StartsWith(employeeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.EndsWith(employeeName) == true);
                            break;
                    }
                    break;
                case EmployeeCertificateListFields.EmployeeTitleName:
                    string employeeTitleName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && o.EmployeeTitleName.Contains(employeeTitleName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && !o.EmployeeTitleName.Contains(employeeTitleName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && Equals(o.EmployeeTitleName, employeeTitleName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && Equals(o.EmployeeTitleName, employeeTitleName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && o.EmployeeTitleName.StartsWith(employeeTitleName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && o.EmployeeTitleName.EndsWith(employeeTitleName) == true);
                            break;
                    }
                    break;
                case EmployeeCertificateListFields.BranchLocationName:
                    string branchLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.Contains(branchLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.Contains(branchLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.StartsWith(branchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.EndsWith(branchLocationName) == true);
                            break;
                    }
                    break;
                case EmployeeCertificateListFields.DepartmentName:
                    string departmentName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.Contains(departmentName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && !o.DepartmentName.Contains(departmentName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, departmentName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, departmentName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.StartsWith(departmentName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.EndsWith(departmentName) == true);
                            break;
                    }
                    break;
                case EmployeeCertificateListFields.DisplayName:
                    string displayName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && o.DisplayName.Contains(displayName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && !o.DisplayName.Contains(displayName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && Equals(o.DisplayName, displayName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && Equals(o.DisplayName, displayName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && o.DisplayName.StartsWith(displayName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DisplayName) && o.DisplayName.EndsWith(displayName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<EmployeeCertificateListViewModel> ApplyPaging(this IQueryable<EmployeeCertificateListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<EmployeeCertificateListViewModel> ApplySorting(this IQueryable<EmployeeCertificateListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<EmployeeCertificateListViewModel> AddSortExpression(IQueryable<EmployeeCertificateListViewModel> data, int sortDirection, string memberName)
        {
            EmployeeCertificateListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case EmployeeCertificateListFields.EmployeeName:
                        data = data.OrderBy(order => order.EmployeeName);
                        break;
                    case EmployeeCertificateListFields.EmployeeTitleName:
                        data = data.OrderBy(order => order.EmployeeTitleName);
                        break;
                    case EmployeeCertificateListFields.IssueDate:
                        data = data.OrderBy(order => order.IssueDate);
                        break;
                    case EmployeeCertificateListFields.ExpirationDate:
                        data = data.OrderBy(order => order.ExpirationDate);
                        break;
                    case EmployeeCertificateListFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                    case EmployeeCertificateListFields.DepartmentName:
                        data = data.OrderBy(order => order.DepartmentName);
                        break;
                    case EmployeeCertificateListFields.DisplayName:
                        data = data.OrderBy(order => order.DisplayName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case EmployeeCertificateListFields.EmployeeName:
                        data = data.OrderByDescending(order => order.EmployeeName);
                        break;
                    case EmployeeCertificateListFields.EmployeeTitleName:
                        data = data.OrderByDescending(order => order.EmployeeTitleName);
                        break;
                    case EmployeeCertificateListFields.IssueDate:
                        data = data.OrderByDescending(order => order.IssueDate);
                        break;
                    case EmployeeCertificateListFields.ExpirationDate:
                        data = data.OrderByDescending(order => order.ExpirationDate);
                        break;
                    case EmployeeCertificateListFields.BranchLocationName:
                        data = data.OrderByDescending(order => order.BranchLocationName);
                        break;
                    case EmployeeCertificateListFields.DepartmentName:
                        data = data.OrderByDescending(order => order.DepartmentName);
                        break;
                    case EmployeeCertificateListFields.DisplayName:
                        data = data.OrderByDescending(order => order.DisplayName);
                        break;
                }
            }
            return data;
        }

        private static EmployeeCertificateListFields GetFieldEnum(string FieldValue)
        {
            return (EmployeeCertificateListFields)Enum.Parse(typeof(EmployeeCertificateListFields), FieldValue);
        }
    }
}
