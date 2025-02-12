using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class AssetEventHistoryCustomBinding
    {
        public enum AssetEventHistoryFields
        {
            Date,
            Time,
            Event,
            AssignedToName,
            AssetLocationName,
            DueDate,
            Status,
            Notes,
            ActionByName,
        }

        public static IQueryable<AssetEventHistoryViewModel> ApplyFiltering(this IQueryable<AssetEventHistoryViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AssetEventHistoryViewModel> ApplyFilter(IQueryable<AssetEventHistoryViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssetEventHistoryFields FilterEnum = (AssetEventHistoryFields)Enum.Parse(typeof(AssetEventHistoryFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AssetEventHistoryFields.Date:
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
                            source = source.Where(o => o.Date.Date > date.Date);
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
                case AssetEventHistoryFields.Time:
                    string time = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Time) && o.Time.Contains(time));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Time) && !o.Time.Contains(time));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Time) && Equals(o.Time, time) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Time) && Equals(o.Time, time) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Time) && o.Time.StartsWith(time) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Time) && o.Time.EndsWith(time) == true);
                            break;
                    }
                    break;
                case AssetEventHistoryFields.Event:
                    string events = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Event) && o.Event.Contains(events));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Event) && !o.Event.Contains(events));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Event) && Equals(o.Event, events) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Event) && Equals(o.Event, events) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Event) && o.Event.StartsWith(events) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Event) && o.Event.EndsWith(events) == true);
                            break;
                    }
                    break;
                case AssetEventHistoryFields.AssignedToName:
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
                case AssetEventHistoryFields.AssetLocationName:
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
                case AssetEventHistoryFields.DueDate:
                    DateTime dueDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && Equals(o.DueDate.Value.Date, dueDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && Equals(o.DueDate.Value.Date, dueDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date > dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date >= dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date < dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date <= dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.DueDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate.HasValue);
                            break;
                    }
                    break;
                case AssetEventHistoryFields.Status:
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
                case AssetEventHistoryFields.Notes:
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
                case AssetEventHistoryFields.ActionByName:
                    string actionByName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ActionByName) && o.ActionByName.Contains(actionByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ActionByName) && !o.ActionByName.Contains(actionByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ActionByName) && Equals(o.ActionByName, actionByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ActionByName) && Equals(o.ActionByName, actionByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ActionByName) && o.ActionByName.StartsWith(actionByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ActionByName) && o.ActionByName.EndsWith(actionByName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<AssetEventHistoryViewModel> ApplyPaging(this IQueryable<AssetEventHistoryViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AssetEventHistoryViewModel> ApplySorting(this IQueryable<AssetEventHistoryViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AssetEventHistoryViewModel> AddSortExpression(IQueryable<AssetEventHistoryViewModel> data, int sortDirection, string memberName)
        {
            AssetEventHistoryFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssetEventHistoryFields.Date:
                        data = data.OrderBy(order => order.Date);
                        break;
                    case AssetEventHistoryFields.Time:
                        data = data.OrderBy(order => order.Time);
                        break;
                    case AssetEventHistoryFields.Event:
                        data = data.OrderBy(order => order.Event);
                        break;
                    case AssetEventHistoryFields.AssignedToName:
                        data = data.OrderBy(order => order.AssignedToName);
                        break;
                    case AssetEventHistoryFields.AssetLocationName:
                        data = data.OrderBy(order => order.AssetLocationName);
                        break;
                    case AssetEventHistoryFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    case AssetEventHistoryFields.Status:
                        data = data.OrderBy(order => order.Status);
                        break;
                    case AssetEventHistoryFields.Notes:
                        data = data.OrderBy(order => order.Notes);
                        break;
                    case AssetEventHistoryFields.ActionByName:
                        data = data.OrderBy(order => order.ActionByName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssetEventHistoryFields.Date:
                        data = data.OrderByDescending(order => order.Date);
                        break;
                    case AssetEventHistoryFields.Time:
                        data = data.OrderByDescending(order => order.Time);
                        break;
                    case AssetEventHistoryFields.Event:
                        data = data.OrderByDescending(order => order.Event);
                        break;
                    case AssetEventHistoryFields.AssignedToName:
                        data = data.OrderByDescending(order => order.AssignedToName);
                        break;
                    case AssetEventHistoryFields.AssetLocationName:
                        data = data.OrderByDescending(order => order.AssetLocationName);
                        break;
                    case AssetEventHistoryFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    case AssetEventHistoryFields.Status:
                        data = data.OrderByDescending(order => order.Status);
                        break;
                    case AssetEventHistoryFields.Notes:
                        data = data.OrderByDescending(order => order.Notes);
                        break;
                    case AssetEventHistoryFields.ActionByName:
                        data = data.OrderByDescending(order => order.ActionByName);
                        break;
                }
            }
            return data;
        }

        private static AssetEventHistoryFields GetFieldEnum(string FieldValue)
        {
            return (AssetEventHistoryFields)Enum.Parse(typeof(AssetEventHistoryFields), FieldValue);
        }
    }
}
