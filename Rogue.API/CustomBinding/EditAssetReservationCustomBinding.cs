using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class EditAssetReservationCustomBinding
    {
        public enum EditAssetReservationFields
        {
            DateReserved,
            StartDate,
            EndDate,
            ReserveTypeName,
            CustomerName,
            CustomerRepresentativeName,
            BranchLocationName,
            AssetLocationName,
            AssignedToName,
            Notes
        }

        public static IQueryable<EditAssetReservationListViewModel> ApplyFiltering(this IQueryable<EditAssetReservationListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<EditAssetReservationListViewModel> ApplyFilter(IQueryable<EditAssetReservationListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            EditAssetReservationFields FilterEnum = (EditAssetReservationFields)Enum.Parse(typeof(EditAssetReservationFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case EditAssetReservationFields.ReserveTypeName:
                    string reserveTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReserveTypeName) && o.ReserveTypeName.Contains(reserveTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReserveTypeName) && !o.ReserveTypeName.Contains(reserveTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReserveTypeName) && Equals(o.ReserveTypeName, reserveTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReserveTypeName) && Equals(o.ReserveTypeName, reserveTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReserveTypeName) && o.ReserveTypeName.StartsWith(reserveTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReserveTypeName) && o.ReserveTypeName.EndsWith(reserveTypeName) == true);
                            break;
                    }
                    break;
                case EditAssetReservationFields.CustomerName:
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
                case EditAssetReservationFields.CustomerRepresentativeName:
                    string customerRepresentativeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentativeName) && o.CustomerRepresentativeName.Contains(customerRepresentativeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentativeName) && !o.CustomerRepresentativeName.Contains(customerRepresentativeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentativeName) && Equals(o.CustomerRepresentativeName, customerRepresentativeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentativeName) && Equals(o.CustomerRepresentativeName, customerRepresentativeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentativeName) && o.CustomerRepresentativeName.StartsWith(customerRepresentativeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerRepresentativeName) && o.CustomerRepresentativeName.EndsWith(customerRepresentativeName) == true));
                            break;
                    }
                    break;
                case EditAssetReservationFields.BranchLocationName:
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
                case EditAssetReservationFields.AssetLocationName:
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
                case EditAssetReservationFields.AssignedToName:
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
                case EditAssetReservationFields.Notes:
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

        public static IQueryable<EditAssetReservationListViewModel> ApplyPaging(this IQueryable<EditAssetReservationListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<EditAssetReservationListViewModel> ApplySorting(this IQueryable<EditAssetReservationListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<EditAssetReservationListViewModel> AddSortExpression(IQueryable<EditAssetReservationListViewModel> data, int sortDirection, string memberName)
        {
            EditAssetReservationFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case EditAssetReservationFields.ReserveTypeName:
                        data = data.OrderBy(order => order.ReserveTypeName);
                        break;
                    case EditAssetReservationFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case EditAssetReservationFields.CustomerRepresentativeName:
                        data = data.OrderBy(order => order.CustomerRepresentativeName);
                        break;
                    case EditAssetReservationFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                    case EditAssetReservationFields.AssetLocationName:
                        data = data.OrderBy(order => order.AssetLocationName);
                        break;
                    case EditAssetReservationFields.AssignedToName:
                        data = data.OrderBy(order => order.AssignedToName);
                        break;
                    case EditAssetReservationFields.Notes:
                        data = data.OrderBy(order => order.Notes);
                        break;
                    case EditAssetReservationFields.StartDate:
                        data = data.OrderBy(order => order.StartDate);
                        break;
                    case EditAssetReservationFields.EndDate:
                        data = data.OrderBy(order => order.EndDate);
                        break;
                    case EditAssetReservationFields.DateReserved:
                        data = data.OrderBy(order => order.DateReserved);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case EditAssetReservationFields.ReserveTypeName:
                        data = data.OrderByDescending(order => order.ReserveTypeName);
                        break;
                    case EditAssetReservationFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case EditAssetReservationFields.CustomerRepresentativeName:
                        data = data.OrderByDescending(order => order.CustomerRepresentativeName);
                        break;
                    case EditAssetReservationFields.BranchLocationName:
                        data = data.OrderByDescending(order => order.BranchLocationName);
                        break;
                    case EditAssetReservationFields.AssetLocationName:
                        data = data.OrderByDescending(order => order.AssetLocationName);
                        break;
                    case EditAssetReservationFields.AssignedToName:
                        data = data.OrderByDescending(order => order.AssignedToName);
                        break;
                    case EditAssetReservationFields.Notes:
                        data = data.OrderByDescending(order => order.Notes);
                        break;
                    case EditAssetReservationFields.StartDate:
                        data = data.OrderByDescending(order => order.StartDate);
                        break;
                    case EditAssetReservationFields.EndDate:
                        data = data.OrderByDescending(order => order.EndDate);
                        break;
                    case EditAssetReservationFields.DateReserved:
                        data = data.OrderByDescending(order => order.DateReserved);
                        break;
                }
            }
            return data;
        }

        private static EditAssetReservationFields GetFieldEnum(string FieldValue)
        {
            return (EditAssetReservationFields)Enum.Parse(typeof(EditAssetReservationFields), FieldValue);
        }
    }
}
