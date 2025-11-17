using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.BidItemCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class ItemCategoryCustomBinding
    {
        public enum ItemCategoryFields
        {
            ItemCategoryName,
            CategoryDescription,
            ApprovedStatus,
            ApprovedBy,
        }

        public static IQueryable<ItemCategoryViewModel> ApplyFiltering(this IQueryable<ItemCategoryViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ItemCategoryViewModel> ApplyFilter(IQueryable<ItemCategoryViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ItemCategoryFields FilterEnum = (ItemCategoryFields)Enum.Parse(typeof(ItemCategoryFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ItemCategoryFields.ItemCategoryName:
                    string itemCategoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.Contains(itemCategoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && !o.ItemCategoryName.Contains(itemCategoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && Equals(o.ItemCategoryName, itemCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && Equals(o.ItemCategoryName, itemCategoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.StartsWith(itemCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.EndsWith(itemCategoryName) == true);
                            break;
                    }
                    break;
                case ItemCategoryFields.CategoryDescription:
                    string categoryDescription = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryDescription) && o.CategoryDescription.Contains(categoryDescription));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryDescription) && !o.CategoryDescription.Contains(categoryDescription));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryDescription) && Equals(o.CategoryDescription, categoryDescription) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryDescription) && Equals(o.CategoryDescription, categoryDescription) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryDescription) && o.CategoryDescription.StartsWith(categoryDescription) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryDescription) && o.CategoryDescription.EndsWith(categoryDescription) == true);
                            break;
                    }
                    break;
                case ItemCategoryFields.ApprovedStatus:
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
                case ItemCategoryFields.ApprovedBy:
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

        public static IQueryable<ItemCategoryViewModel> ApplyPaging(this IQueryable<ItemCategoryViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ItemCategoryViewModel> ApplySorting(this IQueryable<ItemCategoryViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ItemCategoryViewModel> AddSortExpression(IQueryable<ItemCategoryViewModel> data, int sortDirection, string memberName)
        {
            ItemCategoryFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ItemCategoryFields.ItemCategoryName:
                        data = data.OrderBy(order => order.ItemCategoryName);
                        break;
                    case ItemCategoryFields.CategoryDescription:
                        data = data.OrderBy(order => order.CategoryDescription);
                        break;
                    case ItemCategoryFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case ItemCategoryFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ItemCategoryFields.ItemCategoryName:
                        data = data.OrderByDescending(order => order.ItemCategoryName);
                        break;
                    case ItemCategoryFields.CategoryDescription:
                        data = data.OrderByDescending(order => order.CategoryDescription);
                        break;
                    case ItemCategoryFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case ItemCategoryFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static ItemCategoryFields GetFieldEnum(string FieldValue)
        {
            return (ItemCategoryFields)Enum.Parse(typeof(ItemCategoryFields), FieldValue);
        }
    }
}
