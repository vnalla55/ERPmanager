using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class HaulerManagementCustomBinding
    {
        public enum HaulerManagementFields
        {
            HaulerName,
            CreatedDate
        }

        public static IQueryable<HaulerViewModel> ApplyFiltering(this IQueryable<HaulerViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<HaulerViewModel> ApplyFilter(IQueryable<HaulerViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            HaulerManagementFields filterEnum = (HaulerManagementFields)Enum.Parse(typeof(HaulerManagementFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case HaulerManagementFields.HaulerName:
                    string haulerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && o.HaulerName.Contains(haulerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && !o.HaulerName.Contains(haulerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && Equals(o.HaulerName, haulerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && Equals(o.HaulerName, haulerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && o.HaulerName.StartsWith(haulerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.HaulerName) && o.HaulerName.EndsWith(haulerName) == true);
                            break;
                    }
                    break;

                case HaulerManagementFields.CreatedDate:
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
            }
            return source;
        }

        public static IQueryable<HaulerViewModel> ApplyPaging(this IQueryable<HaulerViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<HaulerViewModel> ApplySorting(this IQueryable<HaulerViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<HaulerViewModel> AddSortExpression(IQueryable<HaulerViewModel> data, int sortDirection, string memberName)
        {
            HaulerManagementFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case HaulerManagementFields.HaulerName:
                        data = data.OrderBy(order => order.HaulerName);
                        break;
                    case HaulerManagementFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case HaulerManagementFields.HaulerName:
                        data = data.OrderByDescending(order => order.HaulerName);
                        break;
                    case HaulerManagementFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                }
            }
            return data;
        }

        private static HaulerManagementFields GetFieldEnum(string FieldValue)
        {
            return (HaulerManagementFields)Enum.Parse(typeof(HaulerManagementFields), FieldValue);
        }
    }
}
