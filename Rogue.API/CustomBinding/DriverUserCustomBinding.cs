using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Rogue.API.CustomBinding
{
    public static class DriverUserCustomBinding
    {
        public enum DriverUserFields
        {
            DriverName,
            EmployeeTitle,
            AssignToName,
            Supervisor,
            Status
        }

        public static IQueryable<DriverUserViewModel> ApplyFiltering(this IQueryable<DriverUserViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<DriverUserViewModel> ApplyFilter(IQueryable<DriverUserViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            DriverUserFields FilterEnum = (DriverUserFields)Enum.Parse(typeof(DriverUserFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case DriverUserFields.DriverName:
                    string driverName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DriverName) && o.DriverName.Contains(driverName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DriverName) && !o.DriverName.Contains(driverName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DriverName) && Equals(o.DriverName, driverName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DriverName) && Equals(o.DriverName, driverName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DriverName) && o.DriverName.StartsWith(driverName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DriverName) && o.DriverName.EndsWith(driverName) == true);
                            break;
                    }
                    break;
                case DriverUserFields.EmployeeTitle:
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

                case DriverUserFields.AssignToName:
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
                case DriverUserFields.Supervisor:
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

                case DriverUserFields.Status:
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

        public static IQueryable<DriverUserViewModel> ApplyPaging(this IQueryable<DriverUserViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<DriverUserViewModel> ApplySorting(this IQueryable<DriverUserViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<DriverUserViewModel> AddSortExpression(IQueryable<DriverUserViewModel> data, int sortDirection, string memberName)
        {
            DriverUserFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case DriverUserFields.DriverName:
                        data = data.OrderBy(order => order.DriverName);
                        break;
                    case DriverUserFields.EmployeeTitle:
                        data = data.OrderBy(order => order.EmployeeTitle);
                        break;
                    case DriverUserFields.AssignToName:
                        data = data.OrderBy(order => order.AssignToName);
                        break;
                    case DriverUserFields.Supervisor:
                        data = data.OrderBy(order => order.Supervisor);
                        break;
                    case DriverUserFields.Status:
                        data = data.OrderBy(order => order.Status);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case DriverUserFields.DriverName:
                        data = data.OrderByDescending(order => order.DriverName);
                        break;
                    case DriverUserFields.EmployeeTitle:
                        data = data.OrderByDescending(order => order.EmployeeTitle);
                        break;
                    case DriverUserFields.AssignToName:
                        data = data.OrderByDescending(order => order.AssignToName);
                        break;
                    case DriverUserFields.Supervisor:
                        data = data.OrderByDescending(order => order.Supervisor);
                        break;
                    case DriverUserFields.Status:
                        data = data.OrderByDescending(order => order.Status);
                        break;
                }
            }
            return data;
        }

        private static DriverUserFields GetFieldEnum(string FieldValue)
        {
            return (DriverUserFields)Enum.Parse(typeof(DriverUserFields), FieldValue);
        }
    }
}
