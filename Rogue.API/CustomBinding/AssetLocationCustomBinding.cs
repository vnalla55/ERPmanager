using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.BidClassCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class AssetLocationCustomBinding
    {
        public enum AssetLocationFields
        {
            AssetLocationName,
            BranchLocationName,
            ApprovedStatus,
        }

        public static IQueryable<AssetLocationViewModel> ApplyFiltering(this IQueryable<AssetLocationViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AssetLocationViewModel> ApplyFilter(IQueryable<AssetLocationViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssetLocationFields FilterEnum = (AssetLocationFields)Enum.Parse(typeof(AssetLocationFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AssetLocationFields.AssetLocationName:
                    string assetName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.Contains(assetName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && !o.AssetLocationName.Contains(assetName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && Equals(o.AssetLocationName, assetName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && Equals(o.AssetLocationName, assetName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.StartsWith(assetName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.EndsWith(assetName) == true);
                            break;
                    }
                    break;
                case AssetLocationFields.BranchLocationName:
                    string branchLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.Contains(branchLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.Contains(branchLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.StartsWith(branchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.EndsWith(branchLocationName) == true);
                            break;
                    }
                    break;
                case AssetLocationFields.ApprovedStatus:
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

        public static IQueryable<AssetLocationViewModel> ApplyPaging(this IQueryable<AssetLocationViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AssetLocationViewModel> ApplySorting(this IQueryable<AssetLocationViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AssetLocationViewModel> AddSortExpression(IQueryable<AssetLocationViewModel> data, int sortDirection, string memberName)
        {
            AssetLocationFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssetLocationFields.AssetLocationName:
                        data = data.OrderBy(order => order.AssetLocationName);
                        break;
                    case AssetLocationFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                    case AssetLocationFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssetLocationFields.AssetLocationName:
                        data = data.OrderByDescending(order => order.AssetLocationName);
                        break;
                    case AssetLocationFields.BranchLocationName:
                        data = data.OrderByDescending(order => order.BranchLocationName);
                        break;
                    case AssetLocationFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static AssetLocationFields GetFieldEnum(string FieldValue)
        {
            return (AssetLocationFields)Enum.Parse(typeof(AssetLocationFields), FieldValue);
        }
    }
}
