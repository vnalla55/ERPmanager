using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class TimeOffRequestListCustomBinding
    {
        public enum TimeOffRequestListFields
        {
            EmployeeName,
            SubmittedOn,
            StartDate,
            EndDate,
            TotalHours,
            TimeOffType,
            ApprovedStatus,
            Duration
        }

        public static IQueryable<TimeOffRequestListViewModel> ApplyFiltering(this IQueryable<TimeOffRequestListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<TimeOffRequestListViewModel> ApplyFilter(IQueryable<TimeOffRequestListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            TimeOffRequestListFields FilterEnum = (TimeOffRequestListFields)Enum.Parse(typeof(TimeOffRequestListFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case TimeOffRequestListFields.EmployeeName:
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

                case TimeOffRequestListFields.Duration:
                    string duration = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Duration) && o.Duration.Contains(duration));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Duration) && !o.Duration.Contains(duration));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Duration) && Equals(o.Duration, duration) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Duration) && Equals(o.Duration, duration) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Duration) && o.Duration.StartsWith(duration) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Duration) && o.Duration.EndsWith(duration) == true);
                            break;
                    }
                    break;

                case TimeOffRequestListFields.TimeOffType:
                    string timeOffType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<TimeOffRequestListViewModel>().Where(o => !string.IsNullOrEmpty(o.TimeOffType) && o.TimeOffType.Contains(timeOffType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<TimeOffRequestListViewModel>().Where(o => !string.IsNullOrEmpty(o.TimeOffType) && !o.TimeOffType.Contains(timeOffType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<TimeOffRequestListViewModel>().Where(o => !string.IsNullOrEmpty(o.TimeOffType) && Equals(o.TimeOffType, timeOffType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<TimeOffRequestListViewModel>().Where(o => !string.IsNullOrEmpty(o.TimeOffType) && Equals(o.TimeOffType, timeOffType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<TimeOffRequestListViewModel>().Where(o => !string.IsNullOrEmpty(o.TimeOffType) && o.TimeOffType.StartsWith(timeOffType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<TimeOffRequestListViewModel>().Where(o => !string.IsNullOrEmpty(o.TimeOffType) && o.TimeOffType.EndsWith(timeOffType) == true);
                            break;
                    }
                    break;
                case TimeOffRequestListFields.ApprovedStatus:
                    int approvedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int poListStatus = -1;
                    poListStatus = approvedStatus;
                    if (poListStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedStatus);
                                break;
                        }
                    break;
                case TimeOffRequestListFields.SubmittedOn:
                    DateTime submittedDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.SubmittedOn.Date, submittedDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.SubmittedOn.Date, submittedDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.SubmittedOn.Date > submittedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.SubmittedOn.Date >= submittedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.SubmittedOn.Date < submittedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.SubmittedOn.Date <= submittedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.SubmittedOn == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.SubmittedOn != null);
                            break;
                    }
                    break;
                case TimeOffRequestListFields.StartDate:
                    DateTime startDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.StartDate.Date, startDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.StartDate.Date, startDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.StartDate.Date > startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.StartDate.Date >= startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.StartDate.Date < startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.StartDate.Date <= startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.StartDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.StartDate != null);
                            break;
                    }
                    break;
                case TimeOffRequestListFields.EndDate:
                    DateTime endDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.EndDate.Date, endDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.EndDate.Date, endDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.EndDate.Date > endDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.EndDate.Date >= endDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.EndDate.Date < endDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.EndDate.Date <= endDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.EndDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.EndDate != null);
                            break;
                    }
                    break;








            }
            return source;
        }

        public static IQueryable<TimeOffRequestListViewModel> ApplyPaging(this IQueryable<TimeOffRequestListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<TimeOffRequestListViewModel> ApplySorting(this IQueryable<TimeOffRequestListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<TimeOffRequestListViewModel> AddSortExpression(IQueryable<TimeOffRequestListViewModel> data, int sortDirection, string memberName)
        {
            TimeOffRequestListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case TimeOffRequestListFields.StartDate:
                        data = data.OrderBy(order => order.StartDate);
                        break;
                    case TimeOffRequestListFields.EndDate:
                        data = data.OrderBy(order => order.EndDate);
                        break;
                    case TimeOffRequestListFields.Duration:
                        data = data.OrderBy(order => order.TotalHours);
                        break;
                    case TimeOffRequestListFields.TimeOffType:
                        data = data.ToList().AsQueryable<TimeOffRequestListViewModel>().OrderBy(order => order.TimeOffType);
                        break;
                    case TimeOffRequestListFields.SubmittedOn:
                        data = data.OrderBy(order => order.SubmittedOn);
                        break;
                    case TimeOffRequestListFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case TimeOffRequestListFields.EmployeeName:
                        data = data.OrderByDescending(order => order.EmployeeName);
                        break;
                    case TimeOffRequestListFields.StartDate:
                        data = data.OrderByDescending(order => order.StartDate);
                        break;
                    case TimeOffRequestListFields.EndDate:
                        data = data.OrderByDescending(order => order.EndDate);
                        break;
                    case TimeOffRequestListFields.Duration:
                        data = data.OrderByDescending(order => order.TotalHours);
                        break;
                    case TimeOffRequestListFields.TimeOffType:
                        data = data.ToList().AsQueryable<TimeOffRequestListViewModel>().OrderByDescending(order => order.TimeOffType);
                        break;
                    case TimeOffRequestListFields.SubmittedOn:
                        data = data.OrderByDescending(order => order.SubmittedOn);
                        break;
                    case TimeOffRequestListFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;

                }
            }
            return data;
        }

        private static TimeOffRequestListFields GetFieldEnum(string FieldValue)
        {
            return (TimeOffRequestListFields)Enum.Parse(typeof(TimeOffRequestListFields), FieldValue);
        }

    }
}
