using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class TimeSheetCustomBinding
    {
        public enum TimeSheetFields
        {
            EmployeeName,
            EmployeePayRollType,
            RegularBilliableHours,
            RegularUnBilliableHours,
            TotalRegularHours,
            RegularRate,
            RegularPay,
            OvertimeBilliableHours,
            OvertimeUnBilliableHours,
            TotalOvertimeHours,
            OvertimeRate,
            OvertimePay,
            TotalHours,
            TotalPay
        }

        public static IQueryable<TimeSheetDetailViewModel> ApplyFiltering(this IQueryable<TimeSheetDetailViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<TimeSheetDetailViewModel> ApplyFilter(IQueryable<TimeSheetDetailViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            TimeSheetFields FilterEnum = (TimeSheetFields)Enum.Parse(typeof(TimeSheetFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case TimeSheetFields.EmployeeName:
                    string afenumber = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.Contains(afenumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && !o.EmployeeName.Contains(afenumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, afenumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, afenumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.StartsWith(afenumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.EndsWith(afenumber) == true);
                            break;
                    }
                    break;
                case TimeSheetFields.EmployeePayRollType:
                    string customerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeePayRollType) && o.EmployeePayRollType.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeePayRollType) && !o.EmployeePayRollType.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeePayRollType) && Equals(o.EmployeePayRollType, customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeePayRollType) && Equals(o.EmployeePayRollType, customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeePayRollType) && o.EmployeePayRollType.StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeePayRollType) && o.EmployeePayRollType.EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case TimeSheetFields.RegularBilliableHours:
                    decimal regularBilliableHours = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RegularBilliableHours == regularBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RegularBilliableHours > regularBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RegularBilliableHours >= regularBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RegularBilliableHours < regularBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RegularBilliableHours <= regularBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RegularBilliableHours != regularBilliableHours);
                            break;
                    }
                    break;
                case TimeSheetFields.RegularUnBilliableHours:
                    decimal regularUnBilliableHours = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RegularUnBilliableHours == regularUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RegularUnBilliableHours > regularUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RegularUnBilliableHours >= regularUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RegularUnBilliableHours < regularUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RegularUnBilliableHours <= regularUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RegularUnBilliableHours != regularUnBilliableHours);
                            break;
                    }
                    break;
                case TimeSheetFields.TotalRegularHours:
                    decimal totalRegularHours = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalRegularHours == totalRegularHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalRegularHours > totalRegularHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalRegularHours >= totalRegularHours);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalRegularHours < totalRegularHours);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalRegularHours <= totalRegularHours);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalRegularHours != totalRegularHours);
                            break;
                    }
                    break;
                case TimeSheetFields.RegularRate:
                    decimal regularRate = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RegularRate == regularRate);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RegularRate > regularRate);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RegularRate >= regularRate);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RegularRate < regularRate);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RegularRate <= regularRate);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RegularRate != regularRate);
                            break;
                    }
                    break;
                case TimeSheetFields.RegularPay:
                    decimal regularPay = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RegularPay == regularPay);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RegularPay > regularPay);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RegularPay >= regularPay);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RegularPay < regularPay);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RegularPay <= regularPay);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RegularPay != regularPay);
                            break;
                    }
                    break;
                case TimeSheetFields.OvertimeBilliableHours:
                    decimal overtimeBilliableHours = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OvertimeBilliableHours == overtimeBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OvertimeBilliableHours > overtimeBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OvertimeBilliableHours >= overtimeBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OvertimeBilliableHours < overtimeBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OvertimeBilliableHours <= overtimeBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OvertimeBilliableHours != overtimeBilliableHours);
                            break;
                    }
                    break;
                case TimeSheetFields.OvertimeUnBilliableHours:
                    decimal overtimeUnBilliableHours = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OvertimeUnBilliableHours == overtimeUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OvertimeUnBilliableHours > overtimeUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OvertimeUnBilliableHours >= overtimeUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OvertimeUnBilliableHours < overtimeUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OvertimeUnBilliableHours <= overtimeUnBilliableHours);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OvertimeUnBilliableHours != overtimeUnBilliableHours);
                            break;
                    }
                    break;
                case TimeSheetFields.TotalOvertimeHours:
                    decimal totalOvertimeHours = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalOvertimeHours == totalOvertimeHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalOvertimeHours > totalOvertimeHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalOvertimeHours >= totalOvertimeHours);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalOvertimeHours < totalOvertimeHours);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalOvertimeHours <= totalOvertimeHours);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalOvertimeHours != totalOvertimeHours);
                            break;
                    }
                    break;
                case TimeSheetFields.OvertimePay:
                    decimal overtimePay = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OvertimePay == overtimePay);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OvertimePay > overtimePay);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OvertimePay >= overtimePay);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OvertimePay < overtimePay);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OvertimePay <= overtimePay);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OvertimePay != overtimePay);
                            break;
                    }
                    break;
                case TimeSheetFields.TotalHours:
                    decimal totalHours = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalHours == totalHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalHours > totalHours);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalHours >= totalHours);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalHours < totalHours);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalHours <= totalHours);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalHours != totalHours);
                            break;
                    }
                    break;
                case TimeSheetFields.TotalPay:
                    decimal totalPay = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalPay == totalPay);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalPay > totalPay);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalPay >= totalPay);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalPay < totalPay);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalPay <= totalPay);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalPay != totalPay);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<TimeSheetDetailViewModel> ApplyPaging(this IQueryable<TimeSheetDetailViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<TimeSheetDetailViewModel> ApplySorting(this IQueryable<TimeSheetDetailViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<TimeSheetDetailViewModel> AddSortExpression(IQueryable<TimeSheetDetailViewModel> data, int sortDirection, string memberName)
        {
            TimeSheetFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case TimeSheetFields.EmployeeName:
                        data = data.OrderBy(order => order.EmployeeName);
                        break;
                    case TimeSheetFields.EmployeePayRollType:
                        data = data.OrderBy(order => order.EmployeePayRollType);
                        break;
                    case TimeSheetFields.RegularBilliableHours:
                        data = data.OrderBy(order => order.RegularBilliableHours);
                        break;
                    case TimeSheetFields.RegularUnBilliableHours:
                        data = data.OrderBy(order => order.RegularUnBilliableHours);
                        break;
                    case TimeSheetFields.TotalRegularHours:
                        data = data.OrderBy(order => order.TotalRegularHours);
                        break;
                    case TimeSheetFields.RegularRate:
                        data = data.OrderBy(order => order.RegularRate);
                        break;
                    case TimeSheetFields.RegularPay:
                        data = data.OrderBy(order => order.RegularPay);
                        break;
                    case TimeSheetFields.OvertimeBilliableHours:
                        data = data.OrderBy(order => order.OvertimeBilliableHours);
                        break;
                    case TimeSheetFields.OvertimeUnBilliableHours:
                        data = data.OrderBy(order => order.OvertimeUnBilliableHours);
                        break;
                    case TimeSheetFields.TotalOvertimeHours:
                        data = data.OrderBy(order => order.TotalOvertimeHours);
                        break;
                    case TimeSheetFields.OvertimeRate:
                        data = data.OrderBy(order => order.OvertimeRate);
                        break;
                    case TimeSheetFields.OvertimePay:
                        data = data.OrderBy(order => order.OvertimePay);
                        break;
                    case TimeSheetFields.TotalHours:
                        data = data.OrderBy(order => order.TotalHours);
                        break;
                    case TimeSheetFields.TotalPay:
                        data = data.OrderBy(order => order.TotalPay);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case TimeSheetFields.EmployeeName:
                        data = data.OrderByDescending(order => order.EmployeeName);
                        break;
                    case TimeSheetFields.EmployeePayRollType:
                        data = data.OrderByDescending(order => order.EmployeePayRollType);
                        break;
                    case TimeSheetFields.RegularBilliableHours:
                        data = data.OrderByDescending(order => order.RegularBilliableHours);
                        break;
                    case TimeSheetFields.RegularUnBilliableHours:
                        data = data.OrderByDescending(order => order.RegularUnBilliableHours);
                        break;
                    case TimeSheetFields.TotalRegularHours:
                        data = data.OrderByDescending(order => order.TotalRegularHours);
                        break;
                    case TimeSheetFields.RegularRate:
                        data = data.OrderByDescending(order => order.RegularRate);
                        break;
                    case TimeSheetFields.RegularPay:
                        data = data.OrderByDescending(order => order.RegularPay);
                        break;
                    case TimeSheetFields.OvertimeBilliableHours:
                        data = data.OrderByDescending(order => order.OvertimeBilliableHours);
                        break;
                    case TimeSheetFields.OvertimeUnBilliableHours:
                        data = data.OrderByDescending(order => order.OvertimeUnBilliableHours);
                        break;
                    case TimeSheetFields.TotalOvertimeHours:
                        data = data.OrderByDescending(order => order.TotalOvertimeHours);
                        break;
                    case TimeSheetFields.OvertimeRate:
                        data = data.OrderByDescending(order => order.OvertimeRate);
                        break;
                    case TimeSheetFields.OvertimePay:
                        data = data.OrderByDescending(order => order.OvertimePay);
                        break;
                    case TimeSheetFields.TotalHours:
                        data = data.OrderByDescending(order => order.TotalHours);
                        break;
                    case TimeSheetFields.TotalPay:
                        data = data.OrderByDescending(order => order.TotalPay);
                        break;
                }
            }
            return data;
        }

        private static TimeSheetFields GetFieldEnum(string FieldValue)
        {
            return (TimeSheetFields)Enum.Parse(typeof(TimeSheetFields), FieldValue);
        }
    }
}
