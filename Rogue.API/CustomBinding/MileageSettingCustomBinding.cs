using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class MileageSettingCustomBinding
    {
        public enum MileageSettingFields
        {
            Name,
            CustomerName,
            UOMName,
            Billable,
            BillableRate,
            PayDiemRate,
            ApprovedStatus
        }

        public static IQueryable<MileageSettingListViewModel> ApplyFiltering(this IQueryable<MileageSettingListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<MileageSettingListViewModel> ApplyFilter(IQueryable<MileageSettingListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            MileageSettingFields filterEnum = (MileageSettingFields)Enum.Parse(typeof(MileageSettingFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case MileageSettingFields.Name:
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
                case MileageSettingFields.CustomerName:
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
                //case MileageSettingFields.UOMName:
                //    string UOMName = Convert.ToString(filterDescriptor.Value);
                //    switch (filterDescriptor.OperatorType)
                //    {
                //        case (int)FilterOperatorType.Contains:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && o.Name.Contains(UOMName));
                //            break;
                //        case (int)FilterOperatorType.DoesNotContain:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && !o.Name.Contains(UOMName));
                //            break;
                //        case (int)FilterOperatorType.IsEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && Equals(o.UOMName, UOMName) == true);
                //            break;
                //        case (int)FilterOperatorType.IsNotEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && Equals(o.UOMName, UOMName) == false);
                //            break;
                //        case (int)FilterOperatorType.StartsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && o.UOMName.StartsWith(UOMName) == true);
                //            break;
                //        case (int)FilterOperatorType.EndsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.UOMName) && o.UOMName.EndsWith(UOMName) == true);
                //            break;
                //    }
                //    break;
                case MileageSettingFields.BillableRate:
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
                case MileageSettingFields.PayDiemRate:
                    decimal PayDiemRate = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RatePerMile == PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RatePerMile > PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RatePerMile >= PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RatePerMile < PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RatePerMile <= PayDiemRate);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RatePerMile != PayDiemRate);
                            break;
                    }
                    break;
                case MileageSettingFields.ApprovedStatus:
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
                case MileageSettingFields.Billable:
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

        public static IQueryable<MileageSettingListViewModel> ApplyPaging(this IQueryable<MileageSettingListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<MileageSettingListViewModel> ApplySorting(this IQueryable<MileageSettingListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<MileageSettingListViewModel> AddSortExpression(IQueryable<MileageSettingListViewModel> data, int sortDirection, string memberName)
        {
            MileageSettingFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case MileageSettingFields.Name:
                        data = data.OrderBy(order => order.Name);
                        break;
                    case MileageSettingFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    //case MileageSettingFields.UOMName:
                    //    data = data.OrderBy(order => order.UOMName);
                    //    break;
                    case MileageSettingFields.Billable:
                        data = data.OrderBy(order => order.Billable);
                        break;
                    case MileageSettingFields.BillableRate:
                        data = data.OrderBy(order => order.BillableRate);
                        break;
                    case MileageSettingFields.PayDiemRate:
                        data = data.OrderBy(order => order.RatePerMile);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case MileageSettingFields.Name:
                        data = data.OrderByDescending(order => order.Name);
                        break;
                    case MileageSettingFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    //case MileageSettingFields.UOMName:
                    //    data = data.OrderByDescending(order => order.UOMName);
                    //    break;
                    case MileageSettingFields.Billable:
                        data = data.OrderByDescending(order => order.Billable);
                        break;
                    case MileageSettingFields.BillableRate:
                        data = data.OrderByDescending(order => order.BillableRate);
                        break;
                    case MileageSettingFields.PayDiemRate:
                        data = data.OrderByDescending(order => order.RatePerMile);
                        break;
                }
            }
            return data;
        }

        private static MileageSettingFields GetFieldEnum(string FieldValue)
        {
            return (MileageSettingFields)Enum.Parse(typeof(MileageSettingFields), FieldValue);
        }
    }
}
