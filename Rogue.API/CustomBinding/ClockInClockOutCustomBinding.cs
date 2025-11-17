using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ClockInClockOutCustomBinding
    {
        public enum ClockInClockOutFields
        {
            JobDate,
            EmployeeName,
            SupervisorName,
            ApprovedStatus
        }

        public static IQueryable<ClockInClockOutViewModel> ApplyFiltering(this IQueryable<ClockInClockOutViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ClockInClockOutViewModel> ApplyFilter(IQueryable<ClockInClockOutViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ClockInClockOutFields FilterEnum = (ClockInClockOutFields)Enum.Parse(typeof(ClockInClockOutFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ClockInClockOutFields.JobDate:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.JobDate.Date, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.JobDate.Date, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.JobDate.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.JobDate.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.JobDate.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.JobDate.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.JobDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.JobDate != null);
                            break;
                    }
                    break;
                case ClockInClockOutFields.EmployeeName:
                    string paymentMethodName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.Contains(paymentMethodName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && !o.EmployeeName.Contains(paymentMethodName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, paymentMethodName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, paymentMethodName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.StartsWith(paymentMethodName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.EndsWith(paymentMethodName) == true);
                            break;
                    }
                    break;

                case ClockInClockOutFields.SupervisorName:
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
                case ClockInClockOutFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int jobTicketStatus = -1;
                    jobTicketStatus = status;
                    if (jobTicketStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;

            }
            return source;
        }

        public static IQueryable<ClockInClockOutViewModel> ApplyPaging(this IQueryable<ClockInClockOutViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ClockInClockOutViewModel> ApplySorting(this IQueryable<ClockInClockOutViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ClockInClockOutViewModel> AddSortExpression(IQueryable<ClockInClockOutViewModel> data, int sortDirection, string memberName)
        {
            ClockInClockOutFields ExpressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (ExpressionFields)
                {
                    case ClockInClockOutFields.JobDate:
                        data = data.OrderBy(order => order.JobDate);
                        break;
                    case ClockInClockOutFields.EmployeeName:
                        data = data.OrderBy(order => order.EmployeeName);
                        break;
                    case ClockInClockOutFields.SupervisorName:
                        data = data.OrderBy(order => order.SupervisorName);
                        break;
                    case ClockInClockOutFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (ExpressionFields)
                {
                    case ClockInClockOutFields.JobDate:
                        data = data.OrderByDescending(order => order.JobDate);
                        break;
                    case ClockInClockOutFields.EmployeeName:
                        data = data.OrderByDescending(order => order.EmployeeName);
                        break;
                    case ClockInClockOutFields.SupervisorName:
                        data = data.OrderByDescending(order => order.SupervisorName);
                        break;
                    case ClockInClockOutFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;

                }
            }
            return data;
        }

        private static ClockInClockOutFields GetUserFieldEnum(string FieldValue)
        {
            return (ClockInClockOutFields)Enum.Parse(typeof(ClockInClockOutFields), FieldValue);
        }
    }
}
