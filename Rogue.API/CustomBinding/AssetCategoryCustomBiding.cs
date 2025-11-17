using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.BidClassCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class AssetCategoryCustomBiding
    {
        public enum AssetCategoryFields
        {
            AssetCategoryName,
            ItemCategoryName,
            ItemClassName,
            ApprovedStatus,
        }

        public static IQueryable<AssetCategoryViewModel> ApplyFiltering(this IQueryable<AssetCategoryViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AssetCategoryViewModel> ApplyFilter(IQueryable<AssetCategoryViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssetCategoryFields FilterEnum = (AssetCategoryFields)Enum.Parse(typeof(AssetCategoryFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AssetCategoryFields.AssetCategoryName:
                    string assetCategoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && o.AssetCategoryName.Contains(assetCategoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && !o.AssetCategoryName.Contains(assetCategoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && Equals(o.AssetCategoryName, assetCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && Equals(o.AssetCategoryName, assetCategoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && o.AssetCategoryName.StartsWith(assetCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && o.AssetCategoryName.EndsWith(assetCategoryName) == true);
                            break;
                    }
                    break;
                case AssetCategoryFields.ItemCategoryName:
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
                case AssetCategoryFields.ApprovedStatus:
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
            }
            return source;
        }

        public static IQueryable<AssetCategoryViewModel> ApplyPaging(this IQueryable<AssetCategoryViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AssetCategoryViewModel> ApplySorting(this IQueryable<AssetCategoryViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AssetCategoryViewModel> AddSortExpression(IQueryable<AssetCategoryViewModel> data, int sortDirection, string memberName)
        {
            AssetCategoryFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssetCategoryFields.AssetCategoryName:
                        data = data.OrderBy(order => order.AssetCategoryName);
                        break;
                    case AssetCategoryFields.ItemCategoryName:
                        data = data.OrderBy(order => order.ItemCategoryName);
                        break;
                    case AssetCategoryFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;

                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssetCategoryFields.AssetCategoryName:
                        data = data.OrderByDescending(order => order.AssetCategoryName);
                        break;
                    case AssetCategoryFields.ItemCategoryName:
                        data = data.OrderByDescending(order => order.ItemCategoryName);
                        break;
                    case AssetCategoryFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static AssetCategoryFields GetFieldEnum(string FieldValue)
        {
            return (AssetCategoryFields)Enum.Parse(typeof(AssetCategoryFields), FieldValue);
        }
    }
}
