using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class MergeAssetListCustomBinding
    {
        public enum MergeAssetListFields
        {
            AssetName,
            Relation,
            AssignAssetNo,
            Description,
        }

        public static IQueryable<MergeAssetViewModel> ApplyFiltering(this IQueryable<MergeAssetViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<MergeAssetViewModel> ApplyFilter(IQueryable<MergeAssetViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            MergeAssetListFields FilterEnum = (MergeAssetListFields)Enum.Parse(typeof(MergeAssetListFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case MergeAssetListFields.AssetName:
                    string assetName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetName) && o.AssetName.Contains(assetName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetName) && !o.AssetName.Contains(assetName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetName) && Equals(o.AssetName, assetName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetName) && Equals(o.AssetName, assetName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetName) && o.AssetName.StartsWith(assetName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetName) && o.AssetName.EndsWith(assetName) == true);
                            break;
                    }
                    break;
                case MergeAssetListFields.Relation:
                    string relation = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Relation) && o.Relation.Contains(relation));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Relation) && !o.Relation.Contains(relation));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Relation) && Equals(o.Relation, relation) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Relation) && Equals(o.Relation, relation) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Relation) && o.Relation.StartsWith(relation) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Relation) && o.Relation.EndsWith(relation) == true);
                            break;
                    }
                    break;
                case MergeAssetListFields.AssignAssetNo:
                    string assignAssetNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && o.AssignAssetNo.Contains(assignAssetNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && !o.AssignAssetNo.Contains(assignAssetNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && Equals(o.AssignAssetNo, assignAssetNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && Equals(o.AssignAssetNo, assignAssetNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && o.AssignAssetNo.StartsWith(assignAssetNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && o.AssignAssetNo.EndsWith(assignAssetNo) == true);
                            break;
                    }
                    break;
                case MergeAssetListFields.Description:
                    string description = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.Contains(description));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && !o.Description.Contains(description));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && Equals(o.Description, description) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && Equals(o.Description, description) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.StartsWith(description) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.EndsWith(description) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<MergeAssetViewModel> ApplyPaging(this IQueryable<MergeAssetViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<MergeAssetViewModel> ApplySorting(this IQueryable<MergeAssetViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<MergeAssetViewModel> AddSortExpression(IQueryable<MergeAssetViewModel> data, int sortDirection, string memberName)
        {
            MergeAssetListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case MergeAssetListFields.AssetName:
                        data = data.OrderBy(order => order.AssetName);
                        break;
                    case MergeAssetListFields.Relation:
                        data = data.OrderBy(order => order.Relation);
                        break;
                    case MergeAssetListFields.AssignAssetNo:
                        data = data.OrderBy(order => order.AssignAssetNo);
                        break;
                    case MergeAssetListFields.Description:
                        data = data.OrderBy(order => order.Description);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case MergeAssetListFields.AssetName:
                        data = data.OrderByDescending(order => order.AssetName);
                        break;
                    case MergeAssetListFields.Relation:
                        data = data.OrderByDescending(order => order.Relation);
                        break;
                    case MergeAssetListFields.AssignAssetNo:
                        data = data.OrderByDescending(order => order.AssignAssetNo);
                        break;
                    case MergeAssetListFields.Description:
                        data = data.OrderByDescending(order => order.Description);
                        break;
                }
            }
            return data;
        }

        private static MergeAssetListFields GetFieldEnum(string FieldValue)
        {
            return (MergeAssetListFields)Enum.Parse(typeof(MergeAssetListFields), FieldValue);
        }
    }
}
