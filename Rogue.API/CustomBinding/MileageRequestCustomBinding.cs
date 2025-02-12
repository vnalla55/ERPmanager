using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class MileageRequestCustomBinding
    {
        public enum MileageRequestFields
        {
            Employeename,
            Mileage,
            Billable,
            RatePerMile,
            BillableRate,
            ApprovedStatus,
            Date,
            FieldTicketNumber
        }

        public static IQueryable<MileageRequestListViewModel> ApplyFiltering(this IQueryable<MileageRequestListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<MileageRequestListViewModel> ApplyFilter(IQueryable<MileageRequestListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            MileageRequestFields filterEnum = (MileageRequestFields)Enum.Parse(typeof(MileageRequestFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case MileageRequestFields.Employeename:
                    string itemClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Employeename) && o.Employeename.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Employeename) && !o.Employeename.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Employeename) && Equals(o.Employeename, itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Employeename) && Equals(o.Employeename, itemClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Employeename) && o.Employeename.StartsWith(itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Employeename) && o.Employeename.EndsWith(itemClassName) == true);
                            break;
                    }
                    break;
                case MileageRequestFields.FieldTicketNumber:
                    string FieldTicketNumber = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable<MileageRequestListViewModel>();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FieldTicketNumber) && o.FieldTicketNumber.Contains(FieldTicketNumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FieldTicketNumber) && !o.FieldTicketNumber.Contains(FieldTicketNumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FieldTicketNumber) && Equals(o.FieldTicketNumber, FieldTicketNumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FieldTicketNumber) && Equals(o.FieldTicketNumber, FieldTicketNumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FieldTicketNumber) && o.FieldTicketNumber.StartsWith(FieldTicketNumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.FieldTicketNumber) && o.FieldTicketNumber.EndsWith(FieldTicketNumber) == true);
                            break;
                    }
                    break;

                case MileageRequestFields.Mileage:
                    string categoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Mileage) && o.Mileage.Contains(categoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Mileage) && !o.Mileage.Contains(categoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Mileage) && Equals(o.Mileage, categoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Mileage) && Equals(o.Mileage, categoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Mileage) && o.Mileage.StartsWith(categoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Mileage) && o.Mileage.EndsWith(categoryName) == true);
                            break;
                    }
                    break;
                case MileageRequestFields.Date:
                    DateTime Date = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.Date, Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.Date, Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Date.Date > Date.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Date.Date >= Date.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Date.Date < Date.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Date.Date <= Date.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.Date == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.Date != null);
                            break;
                    }
                    break;
                case MileageRequestFields.BillableRate:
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
                case MileageRequestFields.RatePerMile:
                    decimal RatePerMile = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RatePerMile == RatePerMile);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RatePerMile > RatePerMile);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RatePerMile >= RatePerMile);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RatePerMile < RatePerMile);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RatePerMile <= RatePerMile);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RatePerMile != RatePerMile);
                            break;
                    }
                    break;
                case MileageRequestFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int MileageSettingStatus = -1;
                    MileageSettingStatus = status;
                    if (MileageSettingStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
                case MileageRequestFields.Billable:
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

        public static IQueryable<MileageRequestListViewModel> ApplyPaging(this IQueryable<MileageRequestListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<MileageRequestListViewModel> ApplySorting(this IQueryable<MileageRequestListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<MileageRequestListViewModel> AddSortExpression(IQueryable<MileageRequestListViewModel> data, int sortDirection, string memberName)
        {
            MileageRequestFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case MileageRequestFields.Employeename:
                        data = data.OrderBy(order => order.Employeename);
                        break;
                    case MileageRequestFields.Mileage:
                        data = data.OrderBy(order => order.Mileage);
                        break;
                    case MileageRequestFields.Date:
                        data = data.OrderBy(order => order.Date);
                        break;
                    case MileageRequestFields.Billable:
                        data = data.OrderBy(order => order.Billable);
                        break;
                    case MileageRequestFields.BillableRate:
                        data = data.OrderBy(order => order.BillableRate);
                        break;
                    case MileageRequestFields.RatePerMile:
                        data = data.OrderBy(order => order.RatePerMile);
                        break;
                    case MileageRequestFields.FieldTicketNumber:
                        data = data.ToList().AsQueryable<MileageRequestListViewModel>().OrderBy(order => order.FieldTicketNumber);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case MileageRequestFields.Employeename:
                        data = data.OrderByDescending(order => order.Employeename);
                        break;
                    case MileageRequestFields.Mileage:
                        data = data.OrderByDescending(order => order.Mileage);
                        break;
                    case MileageRequestFields.Date:
                        data = data.OrderByDescending(order => order.Date);
                        break;
                    case MileageRequestFields.Billable:
                        data = data.OrderByDescending(order => order.Billable);
                        break;
                    case MileageRequestFields.BillableRate:
                        data = data.OrderByDescending(order => order.BillableRate);
                        break;
                    case MileageRequestFields.RatePerMile:
                        data = data.OrderByDescending(order => order.RatePerMile);
                        break;
                    case MileageRequestFields.FieldTicketNumber:
                        data = data.ToList().AsQueryable<MileageRequestListViewModel>().OrderByDescending(order => order.FieldTicketNumber);
                        break;
                }
            }
            return data;
        }

        private static MileageRequestFields GetFieldEnum(string FieldValue)
        {
            return (MileageRequestFields)Enum.Parse(typeof(MileageRequestFields), FieldValue);
        }
    }
}
