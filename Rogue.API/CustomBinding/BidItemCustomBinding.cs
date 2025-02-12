using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.AFENumberCustomBinding;
using static Rogue.API.CustomBinding.ItemCodeListCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class BidItemCustomBinding
    {
        public enum BidItemFields
        {
            BidItemNo,
            BidItemName,
            BidClassName,
            CreatedDate,
            ApprovedStatus,
            ApprovedBy,


        }

        public static IQueryable<BidItemViewModel> ApplyFiltering(this IQueryable<BidItemViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<BidItemViewModel> ApplyFilter(IQueryable<BidItemViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            BidItemFields FilterEnum = (BidItemFields)Enum.Parse(typeof(BidItemFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case BidItemFields.BidItemNo:
                    string bidItemNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemNo) && o.BidItemNo.Contains(bidItemNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemNo) && !o.BidItemNo.Contains(bidItemNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemNo) && Equals(o.BidItemNo, bidItemNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemNo) && Equals(o.BidItemNo, bidItemNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemNo) && o.BidItemNo.StartsWith(bidItemNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemNo) && o.BidItemNo.EndsWith(bidItemNo) == true);
                            break;
                    }
                    break;
                case BidItemFields.BidItemName:
                    string bidItemName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && o.BidItemName.Contains(bidItemName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && !o.BidItemName.Contains(bidItemName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && Equals(o.BidItemName, bidItemName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && Equals(o.BidItemName, bidItemName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && o.BidItemName.StartsWith(bidItemName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && o.BidItemName.EndsWith(bidItemName) == true);
                            break;
                    }
                    break;
                case BidItemFields.BidClassName:
                    string bidClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && o.BidClassName.Contains(bidClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && !o.BidClassName.Contains(bidClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && Equals(o.BidClassName, bidClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && Equals(o.BidClassName, bidClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && o.BidClassName.StartsWith(bidClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && o.BidClassName.EndsWith(bidClassName) == true);
                            break;
                    }
                    break;
                case BidItemFields.CreatedDate:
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
                case BidItemFields.ApprovedStatus:
                    int approvedstatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int itemCodeStatus = -1;
                    itemCodeStatus = approvedstatus;
                    if (itemCodeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedstatus);
                                break;
                        }
                    break;
                case BidItemFields.ApprovedBy:
                    string approvedBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.Contains(approvedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && !o.ApprovedBy.Contains(approvedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, approvedBy) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, approvedBy) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.StartsWith(approvedBy) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.EndsWith(approvedBy) == true));
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<BidItemViewModel> ApplyPaging(this IQueryable<BidItemViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<BidItemViewModel> ApplySorting(this IQueryable<BidItemViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<BidItemViewModel> AddSortExpression(IQueryable<BidItemViewModel> data, int sortDirection, string memberName)
        {
            BidItemFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case BidItemFields.BidItemNo:
                        data = data.OrderBy(order => order.BidItemNo);
                        break;
                    case BidItemFields.BidItemName:
                        data = data.OrderBy(order => order.BidItemName);
                        break;
                    case BidItemFields.BidClassName:
                        data = data.OrderBy(order => order.BidClassName);
                        break;
                    case BidItemFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case BidItemFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case BidItemFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case BidItemFields.BidItemNo:
                        data = data.OrderByDescending(order => order.BidItemNo);
                        break;
                    case BidItemFields.BidItemName:
                        data = data.OrderByDescending(order => order.BidItemName);
                        break;
                    case BidItemFields.BidClassName:
                        data = data.OrderByDescending(order => order.BidClassName);
                        break;
                    case BidItemFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case BidItemFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case BidItemFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static BidItemFields GetFieldEnum(string FieldValue)
        {
            return (BidItemFields)Enum.Parse(typeof(BidItemFields), FieldValue);
        }
    }

}
