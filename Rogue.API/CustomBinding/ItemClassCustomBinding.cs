using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.BidItemCustomBinding;
using static Rogue.API.CustomBinding.CustomerForemanCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class ItemClassCustomBinding
    {
        public enum ItemClassFields
        {
            ItemClassName,
            CategoryName,
            ApprovedStatus,
            ApprovedBy,
            BranchesName

        }

        public static IQueryable<ItemClassViewModel> ApplyFiltering(this IQueryable<ItemClassViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ItemClassViewModel> ApplyFilter(IQueryable<ItemClassViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ItemClassFields filterEnum = (ItemClassFields)Enum.Parse(typeof(ItemClassFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case ItemClassFields.ItemClassName:
                    string itemClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && !o.ItemClassName.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName, itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName, itemClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.StartsWith(itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.EndsWith(itemClassName) == true);
                            break;
                    }
                    break;
                case ItemClassFields.ApprovedStatus:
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
                case ItemClassFields.ApprovedBy:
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
                case ItemClassFields.BranchesName:
                    string branchName = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.Contains(branchName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && !o.BranchesName.Contains(branchName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && Equals(o.BranchesName, branchName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && Equals(o.BranchesName, branchName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.StartsWith(branchName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.EndsWith(branchName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<ItemClassViewModel> ApplyPaging(this IQueryable<ItemClassViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ItemClassViewModel> ApplySorting(this IQueryable<ItemClassViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ItemClassViewModel> AddSortExpression(IQueryable<ItemClassViewModel> data, int sortDirection, string memberName)
        {
            ItemClassFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ItemClassFields.ItemClassName:
                        data = data.OrderBy(order => order.ItemClassName);
                        break;
                    case ItemClassFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case ItemClassFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case ItemClassFields.BranchesName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.BranchesName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ItemClassFields.ItemClassName:
                        data = data.OrderByDescending(order => order.ItemClassName);
                        break;
                    case ItemClassFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case ItemClassFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case ItemClassFields.BranchesName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.BranchesName);
                        break;
                }
            }
            return data;
        }

        private static ItemClassFields GetFieldEnum(string FieldValue)
        {
            return (ItemClassFields)Enum.Parse(typeof(ItemClassFields), FieldValue);
        }
    }
}
