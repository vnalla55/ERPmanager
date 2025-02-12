using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class AssetDetailListCustomBinding
    {
        public enum AssetDetailListFields
        {
            Date,
            Status,
            CustomerName,
            CustomerRepName,
            StartDate,
            EndDate,
            BranchLocationName,
            AssetLocationName,
            AssignedToName,
            Notes
        }

        public static IQueryable<AssetDetailViewModel> ApplyFiltering(this IQueryable<AssetDetailViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AssetDetailViewModel> ApplyFilter(IQueryable<AssetDetailViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssetDetailListFields FilterEnum = (AssetDetailListFields)Enum.Parse(typeof(AssetDetailListFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AssetDetailListFields.Date:
                    DateTime date = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.Date.Date, date.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.Date.Date, date.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Date > date.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Date.Date >= date.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Date.Date < date.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Date.Date <= date.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.Date == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.Date != null);
                            break;
                    }
                    break;
                case AssetDetailListFields.Status:
                    string status = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.Contains(status));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && !o.Status.Contains(status));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && Equals(o.Status, status) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && Equals(o.Status, status) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.StartsWith(status) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.EndsWith(status) == true);
                            break;
                    }
                    break;
                case AssetDetailListFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case AssetDetailListFields.CustomerRepName:
                    string customerRepName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepName) && o.CustomerRepName.Contains(customerRepName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepName) && !o.CustomerRepName.Contains(customerRepName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepName) && Equals(o.CustomerRepName, customerRepName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepName) && Equals(o.CustomerRepName, customerRepName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepName) && o.CustomerRepName.StartsWith(customerRepName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepName) && o.CustomerRepName.EndsWith(customerRepName) == true);
                            break;
                    }
                    break;
                case AssetDetailListFields.StartDate:
                    DateTime startDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.StartDate.HasValue && Equals(o.StartDate.Value.Date, startDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.StartDate.HasValue && Equals(o.StartDate.Value.Date, startDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.StartDate.HasValue && o.StartDate.Value.Date > startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.StartDate.HasValue && o.StartDate.Value.Date >= startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.StartDate.HasValue && o.StartDate.Value.Date < startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.StartDate.HasValue && o.StartDate.Value.Date <= startDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.StartDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.StartDate.HasValue);
                            break;
                    }
                    break;
                case AssetDetailListFields.EndDate:
                    DateTime endDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.EndDate.HasValue && Equals(o.EndDate.Value.Date, endDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.EndDate.HasValue && Equals(o.EndDate.Value.Date, endDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.EndDate.HasValue && o.EndDate.Value.Date > endDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.EndDate.HasValue && o.EndDate.Value.Date >= endDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.EndDate.HasValue && o.EndDate.Value.Date < endDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.EndDate.HasValue && o.EndDate.Value.Date <= endDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.EndDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.EndDate.HasValue);
                            break;
                    }
                    break;
                case AssetDetailListFields.BranchLocationName:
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
                case AssetDetailListFields.AssetLocationName:
                    string assetLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.Contains(assetLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && !o.AssetLocationName.Contains(assetLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && Equals(o.AssetLocationName, assetLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && Equals(o.AssetLocationName, assetLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.StartsWith(assetLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.EndsWith(assetLocationName) == true);
                            break;
                    }
                    break;
                case AssetDetailListFields.AssignedToName:
                    string assignedToName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedToName) && o.AssignedToName.Contains(assignedToName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedToName) && !o.AssignedToName.Contains(assignedToName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedToName) && Equals(o.AssignedToName, assignedToName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedToName) && Equals(o.AssignedToName, assignedToName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedToName) && o.AssignedToName.StartsWith(assignedToName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedToName) && o.AssignedToName.EndsWith(assignedToName) == true);
                            break;
                    }
                    break;

                case AssetDetailListFields.Notes:
                    string notes = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Notes) && o.Notes.Contains(notes));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Notes) && !o.Notes.Contains(notes));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Notes) && Equals(o.Notes, notes) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Notes) && Equals(o.Notes, notes) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Notes) && o.Notes.StartsWith(notes) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Notes) && o.Notes.EndsWith(notes) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<AssetDetailViewModel> ApplyPaging(this IQueryable<AssetDetailViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AssetDetailViewModel> ApplySorting(this IQueryable<AssetDetailViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AssetDetailViewModel> AddSortExpression(IQueryable<AssetDetailViewModel> data, int sortDirection, string memberName)
        {
            AssetDetailListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssetDetailListFields.Date:
                        data = data.OrderBy(order => order.Date);
                        break;
                    case AssetDetailListFields.Status:
                        data = data.OrderBy(order => order.Status);
                        break;
                    case AssetDetailListFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case AssetDetailListFields.CustomerRepName:
                        data = data.OrderBy(order => order.CustomerRepName);
                        break;
                    case AssetDetailListFields.StartDate:
                        data = data.OrderBy(order => order.StartDate);
                        break;
                    case AssetDetailListFields.EndDate:
                        data = data.OrderBy(order => order.EndDate);
                        break;
                    case AssetDetailListFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                    case AssetDetailListFields.AssetLocationName:
                        data = data.OrderBy(order => order.AssetLocationName);
                        break;
                    case AssetDetailListFields.AssignedToName:
                        data = data.OrderBy(order => order.AssignedToName);
                        break;
                    case AssetDetailListFields.Notes:
                        data = data.OrderBy(order => order.Notes);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssetDetailListFields.Date:
                        data = data.OrderByDescending(order => order.Date);
                        break;
                    case AssetDetailListFields.Status:
                        data = data.OrderByDescending(order => order.Status);
                        break;
                    case AssetDetailListFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case AssetDetailListFields.CustomerRepName:
                        data = data.OrderByDescending(order => order.CustomerRepName);
                        break;
                    case AssetDetailListFields.StartDate:
                        data = data.OrderByDescending(order => order.StartDate);
                        break;
                    case AssetDetailListFields.EndDate:
                        data = data.OrderByDescending(order => order.EndDate);
                        break;
                    case AssetDetailListFields.BranchLocationName:
                        data = data.OrderByDescending(order => order.BranchLocationName);
                        break;
                    case AssetDetailListFields.AssetLocationName:
                        data = data.OrderByDescending(order => order.AssetLocationName);
                        break;
                    case AssetDetailListFields.AssignedToName:
                        data = data.OrderByDescending(order => order.AssignedToName);
                        break;
                    case AssetDetailListFields.Notes:
                        data = data.OrderByDescending(order => order.Notes);
                        break;
                }
            }
            return data;
        }

        private static AssetDetailListFields GetFieldEnum(string FieldValue)
        {
            return (AssetDetailListFields)Enum.Parse(typeof(AssetDetailListFields), FieldValue);
        }
    }
}
