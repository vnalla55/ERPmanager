using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class PerDiemSettingCustomBinding
    {
        public enum PerDiemSettingFields
        {
            Name,
            CustomerName,
            UOMName,
            Billable,
            BillableRate,
            PayDiemRate,
            ApprovedStatus
        }

        public static IQueryable<PerDiemSettingListViewModel> ApplyFiltering(this IQueryable<PerDiemSettingListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<PerDiemSettingListViewModel> ApplyFilter(IQueryable<PerDiemSettingListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PerDiemSettingFields filterEnum = (PerDiemSettingFields)Enum.Parse(typeof(PerDiemSettingFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case PerDiemSettingFields.Name:
                    string Name = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.Contains(Name));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && !o.Name.Contains(Name));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && Equals(o.Name, Name) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && Equals(o.Name, Name) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.StartsWith(Name) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.EndsWith(Name) == true);
                            break;
                    }
                    break;
                case PerDiemSettingFields.CustomerName:
                    string CustomerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.Name.Contains(CustomerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.Name.Contains(CustomerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, CustomerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, CustomerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(CustomerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(CustomerName) == true);
                            break;
                    }
                    break;
                case PerDiemSettingFields.UOMName:
                    string UOMName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && o.Name.Contains(UOMName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && !o.Name.Contains(UOMName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && Equals(o.UOMName, UOMName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && Equals(o.UOMName, UOMName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && o.UOMName.StartsWith(UOMName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && o.UOMName.EndsWith(UOMName) == true);
                            break;
                    }
                    break;
                case PerDiemSettingFields.BillableRate:
                    decimal BillableRate = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.BillableRate == BillableRate);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.BillableRate > BillableRate);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.BillableRate >= BillableRate);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.BillableRate < BillableRate);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.BillableRate <= BillableRate);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.BillableRate != BillableRate);
                            break;
                    }
                    break;
                case PerDiemSettingFields.PayDiemRate:
                    decimal PayDiemRate = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.PayDiemRate == PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.PayDiemRate > PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.PayDiemRate >= PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.PayDiemRate < PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.PayDiemRate <= PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.PayDiemRate != PayDiemRate);
                            break;
                    }
                    break;
                case PerDiemSettingFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int perDiemSettingStatus = -1;
                    perDiemSettingStatus = status;
                    if (perDiemSettingStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
                case PerDiemSettingFields.Billable:
                    string bilable = filterDescriptor.Value.ToString();
                    if (!string.IsNullOrEmpty(bilable))
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.Billable == bilable);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<PerDiemSettingListViewModel> ApplyPaging(this IQueryable<PerDiemSettingListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<PerDiemSettingListViewModel> ApplySorting(this IQueryable<PerDiemSettingListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<PerDiemSettingListViewModel> AddSortExpression(IQueryable<PerDiemSettingListViewModel> data, int sortDirection, string memberName)
        {
            PerDiemSettingFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PerDiemSettingFields.Name:
                        data = data.OrderBy(order => order.Name);
                        break;
                    case PerDiemSettingFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case PerDiemSettingFields.UOMName:
                        data = data.OrderBy(order => order.UOMName);
                        break;
                    case PerDiemSettingFields.Billable:
                        data = data.OrderBy(order => order.Billable);
                        break;
                    case PerDiemSettingFields.BillableRate:
                        data = data.OrderBy(order => order.BillableRate);
                        break;
                    case PerDiemSettingFields.PayDiemRate:
                        data = data.OrderBy(order => order.PayDiemRate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PerDiemSettingFields.Name:
                        data = data.OrderByDescending(order => order.Name);
                        break;
                    case PerDiemSettingFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case PerDiemSettingFields.UOMName:
                        data = data.OrderByDescending(order => order.UOMName);
                        break;
                    case PerDiemSettingFields.Billable:
                        data = data.OrderByDescending(order => order.Billable);
                        break;
                    case PerDiemSettingFields.BillableRate:
                        data = data.OrderByDescending(order => order.BillableRate);
                        break;
                    case PerDiemSettingFields.PayDiemRate:
                        data = data.OrderByDescending(order => order.PayDiemRate);
                        break;
                }
            }
            return data;
        }

        private static PerDiemSettingFields GetFieldEnum(string FieldValue)
        {
            return (PerDiemSettingFields)Enum.Parse(typeof(PerDiemSettingFields), FieldValue);
        }
    }
}
