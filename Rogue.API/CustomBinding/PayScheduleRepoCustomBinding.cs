using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class PayScheduleRepoCustomBinding
    {
        public enum PayScheduleNameFields
        {
            PayScheduleName,
            PayFrequencyName,
            BeginningNextPayPeriodDate,
            PayrollEndDate,
            NextPaydayDate,
            Default,
            IsDefaultPaySchedule,
            EmployeeAssigned,
            CreatedDate,
            CurrentPayScheduleStartDate,
            CurrentPayScheduleEndDate,
            CurrentPaySchedulePaydayDate
        }

        public static IQueryable<PayScheduleViewModel> ApplyFiltering(this IQueryable<PayScheduleViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<PayScheduleViewModel> ApplyFilter(IQueryable<PayScheduleViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PayScheduleNameFields filterEnum = (PayScheduleNameFields)Enum.Parse(typeof(PayScheduleNameFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case PayScheduleNameFields.PayScheduleName:
                    string payScheduleName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayScheduleName) && o.PayScheduleName.Contains(payScheduleName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayScheduleName) && !o.PayScheduleName.Contains(payScheduleName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayScheduleName) && Equals(o.PayScheduleName, payScheduleName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayScheduleName) && Equals(o.PayScheduleName, payScheduleName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayScheduleName) && o.PayScheduleName.StartsWith(payScheduleName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayScheduleName) && o.PayScheduleName.EndsWith(payScheduleName) == true);
                            break;
                    }
                    break;
                case PayScheduleNameFields.PayFrequencyName:
                    string payFrequencyName = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayFrequencyName) && o.PayFrequencyName.Contains(payFrequencyName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayFrequencyName) && !o.PayFrequencyName.Contains(payFrequencyName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayFrequencyName) && Equals(o.PayFrequencyName, payFrequencyName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayFrequencyName) && Equals(o.PayFrequencyName, payFrequencyName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayFrequencyName) && o.PayFrequencyName.StartsWith(payFrequencyName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PayFrequencyName) && o.PayFrequencyName.EndsWith(payFrequencyName) == true);
                            break;
                    }
                    break;

                case PayScheduleNameFields.BeginningNextPayPeriodDate:
                    DateTime beginningNextPayPeriodDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.BeginningNextPayPeriodDate.Date, beginningNextPayPeriodDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.BeginningNextPayPeriodDate.Date, beginningNextPayPeriodDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.BeginningNextPayPeriodDate.Date > beginningNextPayPeriodDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.BeginningNextPayPeriodDate.Date >= beginningNextPayPeriodDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.BeginningNextPayPeriodDate.Date < beginningNextPayPeriodDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.BeginningNextPayPeriodDate.Date <= beginningNextPayPeriodDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.BeginningNextPayPeriodDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.BeginningNextPayPeriodDate != null);
                            break;
                    }
                    break;

                case PayScheduleNameFields.PayrollEndDate:
                    DateTime payrollEndDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.PayrollEndDate.HasValue && Equals(o.PayrollEndDate.Value.Date, payrollEndDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.PayrollEndDate.HasValue && Equals(o.PayrollEndDate.Value.Date, payrollEndDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.PayrollEndDate.HasValue && o.PayrollEndDate.Value.Date > payrollEndDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.PayrollEndDate.HasValue && o.PayrollEndDate.Value.Date >= payrollEndDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.PayrollEndDate.HasValue && o.PayrollEndDate.Value.Date < payrollEndDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.PayrollEndDate.HasValue && o.PayrollEndDate.Value.Date <= payrollEndDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.PayrollEndDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.PayrollEndDate != null);
                            break;
                    }
                    break;

                case PayScheduleNameFields.NextPaydayDate:
                    DateTime nextPaydayDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.NextPaydayDate.HasValue && Equals(o.NextPaydayDate.Value.Date, nextPaydayDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.NextPaydayDate.HasValue && Equals(o.NextPaydayDate.Value.Date, nextPaydayDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.NextPaydayDate.HasValue && o.NextPaydayDate.Value.Date > nextPaydayDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.NextPaydayDate.HasValue && o.NextPaydayDate.Value.Date >= nextPaydayDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.NextPaydayDate.HasValue && o.NextPaydayDate.Value.Date < nextPaydayDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.NextPaydayDate.HasValue && o.NextPaydayDate.Value.Date <= nextPaydayDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.NextPaydayDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.NextPaydayDate != null);
                            break;
                    }
                    break;

                case PayScheduleNameFields.CurrentPayScheduleStartDate:
                    DateTime currentPayScheduleStartDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.CurrentPayScheduleStartDate.HasValue && Equals(o.CurrentPayScheduleStartDate.Value.Date, currentPayScheduleStartDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.CurrentPayScheduleStartDate.HasValue && Equals(o.CurrentPayScheduleStartDate.Value.Date, currentPayScheduleStartDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentPayScheduleStartDate.HasValue && o.CurrentPayScheduleStartDate.Value.Date > currentPayScheduleStartDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentPayScheduleStartDate.HasValue && o.CurrentPayScheduleStartDate.Value.Date >= currentPayScheduleStartDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentPayScheduleStartDate.HasValue && o.CurrentPayScheduleStartDate.Value.Date < currentPayScheduleStartDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentPayScheduleStartDate.HasValue && o.CurrentPayScheduleStartDate.Value.Date <= currentPayScheduleStartDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CurrentPayScheduleStartDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CurrentPayScheduleStartDate != null);
                            break;
                    }
                    break;

                case PayScheduleNameFields.CurrentPayScheduleEndDate:
                    DateTime currentPayScheduleEndDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.CurrentPayScheduleEndDate.HasValue && Equals(o.CurrentPayScheduleEndDate.Value.Date, currentPayScheduleEndDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.CurrentPayScheduleEndDate.HasValue && Equals(o.CurrentPayScheduleEndDate.Value.Date, currentPayScheduleEndDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentPayScheduleEndDate.HasValue && o.CurrentPayScheduleEndDate.Value.Date > currentPayScheduleEndDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentPayScheduleEndDate.HasValue && o.CurrentPayScheduleEndDate.Value.Date >= currentPayScheduleEndDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentPayScheduleEndDate.HasValue && o.CurrentPayScheduleEndDate.Value.Date < currentPayScheduleEndDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentPayScheduleEndDate.HasValue && o.CurrentPayScheduleEndDate.Value.Date <= currentPayScheduleEndDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CurrentPayScheduleEndDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CurrentPayScheduleEndDate != null);
                            break;
                    }
                    break;

                case PayScheduleNameFields.CurrentPaySchedulePaydayDate:
                    DateTime currentPaySchedulePaydayDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.CurrentPaySchedulePaydayDate.HasValue && Equals(o.CurrentPaySchedulePaydayDate.Value.Date, currentPaySchedulePaydayDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.CurrentPaySchedulePaydayDate.HasValue && Equals(o.CurrentPaySchedulePaydayDate.Value.Date, currentPaySchedulePaydayDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentPaySchedulePaydayDate.HasValue && o.CurrentPaySchedulePaydayDate.Value.Date > currentPaySchedulePaydayDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentPaySchedulePaydayDate.HasValue && o.CurrentPaySchedulePaydayDate.Value.Date >= currentPaySchedulePaydayDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentPaySchedulePaydayDate.HasValue && o.CurrentPaySchedulePaydayDate.Value.Date < currentPaySchedulePaydayDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentPaySchedulePaydayDate.HasValue && o.CurrentPaySchedulePaydayDate.Value.Date <= currentPaySchedulePaydayDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CurrentPaySchedulePaydayDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CurrentPaySchedulePaydayDate != null);
                            break;
                    }
                    break;


                case PayScheduleNameFields.Default:

                    string Default = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Default) && o.Default.Contains(Default));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Default) && !o.Default.Contains(Default));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Default) && Equals(o.Default, Default) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Default) && Equals(o.Default, Default) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Default) && o.Default.StartsWith(Default) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Default) && o.Default.EndsWith(Default) == true);
                            break;
                    }
                    break;



                case PayScheduleNameFields.EmployeeAssigned:
                    decimal employeeAssigned = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.EmployeeAssigned == employeeAssigned);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.EmployeeAssigned > employeeAssigned);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.EmployeeAssigned >= employeeAssigned);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.EmployeeAssigned < employeeAssigned);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.EmployeeAssigned <= employeeAssigned);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.EmployeeAssigned != employeeAssigned);
                            break;
                    }
                    break;

                case PayScheduleNameFields.CreatedDate:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CreatedDate.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CreatedDate.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CreatedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CreatedDate != null);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<PayScheduleViewModel> ApplyPaging(this IQueryable<PayScheduleViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<PayScheduleViewModel> ApplySorting(this IQueryable<PayScheduleViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<PayScheduleViewModel> AddSortExpression(IQueryable<PayScheduleViewModel> data, int sortDirection, string memberName)
        {
            PayScheduleNameFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PayScheduleNameFields.PayScheduleName:
                        data = data.OrderBy(order => order.PayScheduleName);
                        break;
                    case PayScheduleNameFields.PayFrequencyName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.PayFrequencyName);
                        break;
                    case PayScheduleNameFields.BeginningNextPayPeriodDate:
                        data = data.OrderBy(order => order.BeginningNextPayPeriodDate);
                        break;
                    case PayScheduleNameFields.PayrollEndDate:
                        data = data.OrderBy(order => order.PayrollEndDate);
                        break;
                    case PayScheduleNameFields.NextPaydayDate:
                        data = data.OrderBy(order => order.NextPaydayDate);
                        break;
                    case PayScheduleNameFields.CurrentPayScheduleStartDate:
                        data = data.OrderBy(order => order.CurrentPayScheduleStartDate);
                        break;
                    case PayScheduleNameFields.CurrentPayScheduleEndDate:
                        data = data.OrderBy(order => order.CurrentPayScheduleEndDate);
                        break;
                    case PayScheduleNameFields.CurrentPaySchedulePaydayDate:
                        data = data.OrderBy(order => order.CurrentPaySchedulePaydayDate);
                        break;
                    case PayScheduleNameFields.Default:
                        data = data.OrderBy(order => order.Default);
                        break;
                    case PayScheduleNameFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PayScheduleNameFields.PayScheduleName:
                        data = data.OrderByDescending(order => order.PayScheduleName);
                        break;
                    case PayScheduleNameFields.PayFrequencyName:

                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.PayFrequencyName);
                        break;
                    case PayScheduleNameFields.BeginningNextPayPeriodDate:
                        data = data.OrderByDescending(order => order.BeginningNextPayPeriodDate);
                        break;
                    case PayScheduleNameFields.PayrollEndDate:
                        data = data.OrderByDescending(order => order.PayrollEndDate);
                        break;
                    case PayScheduleNameFields.NextPaydayDate:
                        data = data.OrderByDescending(order => order.NextPaydayDate);
                        break;
                    case PayScheduleNameFields.CurrentPayScheduleStartDate:
                        data = data.OrderByDescending(order => order.CurrentPayScheduleStartDate);
                        break;
                    case PayScheduleNameFields.CurrentPayScheduleEndDate:
                        data = data.OrderByDescending(order => order.CurrentPayScheduleEndDate);
                        break;
                    case PayScheduleNameFields.CurrentPaySchedulePaydayDate:
                        data = data.OrderByDescending(order => order.CurrentPaySchedulePaydayDate);
                        break;
                    case PayScheduleNameFields.Default:
                        data = data.OrderByDescending(order => order.Default);
                        break;
                    case PayScheduleNameFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                }
            }
            return data;
        }

        private static PayScheduleNameFields GetFieldEnum(string FieldValue)
        {
            return (PayScheduleNameFields)Enum.Parse(typeof(PayScheduleNameFields), FieldValue);
        }
    }
}
