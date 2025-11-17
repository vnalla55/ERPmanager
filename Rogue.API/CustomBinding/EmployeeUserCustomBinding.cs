using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class EmployeeUserCustomBinding
    {
        public enum EmployeeUserFields
        {
            EmployeeName,
            EmployeeTitle,
            AssignToName,
            Supervisor,
            Status
        }

        public static IQueryable<EmployeeUserViewModel> ApplyFiltering(this IQueryable<EmployeeUserViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<EmployeeUserViewModel> ApplyFilter(IQueryable<EmployeeUserViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            EmployeeUserFields FilterEnum = (EmployeeUserFields)Enum.Parse(typeof(EmployeeUserFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case EmployeeUserFields.EmployeeName:
                    string EmployeeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.Contains(EmployeeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && !o.EmployeeName.Contains(EmployeeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, EmployeeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, EmployeeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.StartsWith(EmployeeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.EndsWith(EmployeeName) == true);
                            break;
                    }
                    break;
                case EmployeeUserFields.EmployeeTitle:
                    string EmployeeTitle = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && o.EmployeeTitle.Contains(EmployeeTitle));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && !o.EmployeeTitle.Contains(EmployeeTitle));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && Equals(o.EmployeeTitle, EmployeeTitle) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && Equals(o.EmployeeTitle, EmployeeTitle) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && o.EmployeeTitle.StartsWith(EmployeeTitle) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitle) && o.EmployeeTitle.EndsWith(EmployeeTitle) == true);
                            break;
                    }
                    break;

                case EmployeeUserFields.AssignToName:
                    string assignToName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.Contains(assignToName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignToName) && !o.AssignToName.Contains(assignToName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignToName) && Equals(o.AssignToName, assignToName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignToName) && Equals(o.AssignToName, assignToName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.StartsWith(assignToName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.EndsWith(assignToName) == true);
                            break;
                    }
                    break;
                case EmployeeUserFields.Supervisor:
                    string Supervisor = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && o.Supervisor.Contains(Supervisor));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && !o.Supervisor.Contains(Supervisor));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && Equals(o.Supervisor, Supervisor) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && Equals(o.Supervisor, Supervisor) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && o.Supervisor.StartsWith(Supervisor) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && o.Supervisor.EndsWith(Supervisor) == true);
                            break;
                    }
                    break;

                case EmployeeUserFields.Status:
                    string Status = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.Contains(Status));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && !o.Status.Contains(Status));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && Equals(o.Status, Status) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && Equals(o.Status, Status) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.StartsWith(Status) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.EndsWith(Status) == true);
                            break;
                    }
                    break;


            }
            return source;
        }

        public static IQueryable<EmployeeUserViewModel> ApplyPaging(this IQueryable<EmployeeUserViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<EmployeeUserViewModel> ApplySorting(this IQueryable<EmployeeUserViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<EmployeeUserViewModel> AddSortExpression(IQueryable<EmployeeUserViewModel> data, int sortDirection, string memberName)
        {
            EmployeeUserFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case EmployeeUserFields.EmployeeName:
                        data = data.OrderBy(order => order.EmployeeName);
                        break;
                    case EmployeeUserFields.EmployeeTitle:
                        data = data.OrderBy(order => order.EmployeeTitle);
                        break;
                    case EmployeeUserFields.AssignToName:
                        data = data.OrderBy(order => order.AssignToName);
                        break;
                    case EmployeeUserFields.Supervisor:
                        data = data.OrderBy(order => order.Supervisor);
                        break;
                    case EmployeeUserFields.Status:
                        data = data.OrderBy(order => order.Status);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case EmployeeUserFields.EmployeeName:
                        data = data.OrderByDescending(order => order.EmployeeName);
                        break;
                    case EmployeeUserFields.EmployeeTitle:
                        data = data.OrderByDescending(order => order.EmployeeTitle);
                        break;
                    case EmployeeUserFields.AssignToName:
                        data = data.OrderByDescending(order => order.AssignToName);
                        break;
                    case EmployeeUserFields.Supervisor:
                        data = data.OrderByDescending(order => order.Supervisor);
                        break;
                    case EmployeeUserFields.Status:
                        data = data.OrderByDescending(order => order.Status);
                        break;
                }
            }
            return data;
        }

        private static EmployeeUserFields GetFieldEnum(string FieldValue)
        {
            return (EmployeeUserFields)Enum.Parse(typeof(EmployeeUserFields), FieldValue);
        }
    }
}
