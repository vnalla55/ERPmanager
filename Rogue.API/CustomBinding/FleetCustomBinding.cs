using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class FleetCustomBinding
    {
        public enum FleetFields
        {
            FleetName,
            EmployeeName
        }

        public static IQueryable<FleetViewModel> ApplyFiltering(this IQueryable<FleetViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<FleetViewModel> ApplyFilter(IQueryable<FleetViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            FleetFields FilterEnum = (FleetFields)Enum.Parse(typeof(FleetFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case FleetFields.FleetName:
                    string fleetName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FleetName) && o.FleetName.Contains(fleetName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FleetName) && !o.FleetName.Contains(fleetName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FleetName) && Equals(o.FleetName, fleetName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FleetName) && Equals(o.FleetName, fleetName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FleetName) && o.FleetName.StartsWith(fleetName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FleetName) && o.FleetName.EndsWith(fleetName) == true);
                            break;
                    }
                    break;
                case FleetFields.EmployeeName:
                    string employeeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.FleetName.Contains(employeeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && !o.FleetName.Contains(employeeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.FleetName, employeeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.FleetName, employeeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.FleetName.StartsWith(employeeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.FleetName.EndsWith(employeeName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<FleetViewModel> ApplyPaging(this IQueryable<FleetViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<FleetViewModel> ApplySorting(this IQueryable<FleetViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<FleetViewModel> AddSortExpression(IQueryable<FleetViewModel> data, int sortDirection, string memberName)
        {
            FleetFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case FleetFields.FleetName:
                        data = data.OrderBy(order => order.FleetName);
                        break;
                    case FleetFields.EmployeeName:
                        data = data.OrderBy(order => order.EmployeeName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case FleetFields.FleetName:
                        data = data.OrderByDescending(order => order.FleetName);
                        break;
                    case FleetFields.EmployeeName:
                        data = data.OrderByDescending(order => order.EmployeeName);
                        break;
                }
            }
            return data;
        }

        private static FleetFields GetFieldEnum(string FieldValue)
        {
            return (FleetFields)Enum.Parse(typeof(FleetFields), FieldValue);
        }
    }
}
