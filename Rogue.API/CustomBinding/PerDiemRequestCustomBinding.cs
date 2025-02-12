using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class PerDiemRequestCustomBinding
    {
        public enum PerDiemRequestFields
        {
            EmployeeName,
            PerDiem,
            ApprovedStatusText,
            Date,
            UOMName,
            Billable,
            BillableRate,
            PayDiemRate,
            ApprovedStatus
        }

        public static IQueryable<PerDiemRequestListViewModel> ApplyFiltering(this IQueryable<PerDiemRequestListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<PerDiemRequestListViewModel> ApplyFilter(IQueryable<PerDiemRequestListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PerDiemRequestFields filterEnum = (PerDiemRequestFields)Enum.Parse(typeof(PerDiemRequestFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case PerDiemRequestFields.EmployeeName:
                    string itemClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && !o.EmployeeName.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, itemClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.StartsWith(itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.EndsWith(itemClassName) == true);
                            break;
                    }
                    break;
                case PerDiemRequestFields.PerDiem:
                    string categoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PerDiem) && o.PerDiem.Contains(categoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PerDiem) && !o.PerDiem.Contains(categoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PerDiem) && Equals(o.PerDiem, categoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PerDiem) && Equals(o.PerDiem, categoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PerDiem) && o.PerDiem.StartsWith(categoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PerDiem) && o.PerDiem.EndsWith(categoryName) == true);
                            break;
                    }
                    break;
                case PerDiemRequestFields.ApprovedStatusText:
                    string onboardingStatus = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && o.ApprovedStatusText.Contains(onboardingStatus));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && !o.ApprovedStatusText.Contains(onboardingStatus));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && Equals(o.ApprovedStatusText, onboardingStatus) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && Equals(o.ApprovedStatusText, onboardingStatus) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && o.ApprovedStatusText.StartsWith(onboardingStatus) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && o.ApprovedStatusText.EndsWith(onboardingStatus) == true);
                            break;
                    }
                    break;
                case PerDiemRequestFields.Date:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.Date.HasValue, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.Date.HasValue, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Date.Value.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Date.Value.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Date.Value.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Date.Value.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.Date == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.Date != null);
                            break;
                    }
                    break;
                case PerDiemRequestFields.UOMName:
                    string UOMName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && o.UOMName.Contains(UOMName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && !o.UOMName.Contains(UOMName));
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
                case PerDiemRequestFields.BillableRate:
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
                case PerDiemRequestFields.PayDiemRate:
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
                case PerDiemRequestFields.ApprovedStatus:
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
                case PerDiemRequestFields.Billable:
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

        public static IQueryable<PerDiemRequestListViewModel> ApplyPaging(this IQueryable<PerDiemRequestListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<PerDiemRequestListViewModel> ApplySorting(this IQueryable<PerDiemRequestListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<PerDiemRequestListViewModel> AddSortExpression(IQueryable<PerDiemRequestListViewModel> data, int sortDirection, string memberName)
        {
            PerDiemRequestFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PerDiemRequestFields.EmployeeName:
                        data = data.OrderBy(order => order.EmployeeName);
                        break;
                    case PerDiemRequestFields.PerDiem:
                        data = data.OrderBy(order => order.PerDiem);
                        break;
                    case PerDiemRequestFields.ApprovedStatusText:
                        data = data.OrderBy(order => order.ApprovedStatusText);
                        break;
                    case PerDiemRequestFields.Date:
                        data = data.OrderBy(order => order.Date);
                        break;
                    case PerDiemRequestFields.UOMName:
                        data = data.OrderBy(order => order.UOMName);
                        break;
                    case PerDiemRequestFields.Billable:
                        data = data.OrderBy(order => order.Billable);
                        break;
                    case PerDiemRequestFields.BillableRate:
                        data = data.OrderBy(order => order.BillableRate);
                        break;
                    case PerDiemRequestFields.PayDiemRate:
                        data = data.OrderBy(order => order.PayDiemRate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PerDiemRequestFields.EmployeeName:
                        data = data.OrderByDescending(order => order.EmployeeName);
                        break;
                    case PerDiemRequestFields.PerDiem:
                        data = data.OrderByDescending(order => order.PerDiem);
                        break;
                    case PerDiemRequestFields.ApprovedStatusText:
                        data = data.OrderByDescending(order => order.ApprovedStatusText);
                        break;
                    case PerDiemRequestFields.Date:
                        data = data.OrderByDescending(order => order.Date);
                        break;
                    case PerDiemRequestFields.UOMName:
                        data = data.OrderByDescending(order => order.UOMName);
                        break;
                    case PerDiemRequestFields.Billable:
                        data = data.OrderByDescending(order => order.Billable);
                        break;
                    case PerDiemRequestFields.BillableRate:
                        data = data.OrderByDescending(order => order.BillableRate);
                        break;
                    case PerDiemRequestFields.PayDiemRate:
                        data = data.OrderByDescending(order => order.PayDiemRate);
                        break;
                }
            }
            return data;
        }

        private static PerDiemRequestFields GetFieldEnum(string FieldValue)
        {
            return (PerDiemRequestFields)Enum.Parse(typeof(PerDiemRequestFields), FieldValue);
        }
    }
}
