using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class HolidayCustomBinding
    {
        public enum HolidayFields
        {
            Name,
            Date
        }

        public static IQueryable<HolidayMasterViewModel> ApplyFiltering(this IQueryable<HolidayMasterViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<HolidayMasterViewModel> ApplyFilter(IQueryable<HolidayMasterViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            HolidayFields FilterEnum = (HolidayFields)Enum.Parse(typeof(HolidayFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case HolidayFields.Name:
                    string Name = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.Contains(Name));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && !o.Name.Contains(Name));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && Equals(o.Name, Name) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && Equals(o.Name, Name) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.StartsWith(Name) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.EndsWith(Name) == true);
                            break;
                    }
                    break;

                case HolidayFields.Date:
                    DateTime Date = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.Date.Date, Date.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.Date.Date, Date.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Date.Date > Date.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Date.Date >= Date.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Date.Date < Date.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Date.Date <= Date.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.Date == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.Date != null);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<HolidayMasterViewModel> ApplyPaging(this IQueryable<HolidayMasterViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<HolidayMasterViewModel> ApplySorting(this IQueryable<HolidayMasterViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<HolidayMasterViewModel> AddSortExpression(IQueryable<HolidayMasterViewModel> data, int sortDirection, string memberName)
        {
            HolidayFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case HolidayFields.Name:
                        data = data.OrderBy(order => order.Name);
                        break;
                    case HolidayFields.Date:
                        data = data.OrderBy(order => order.Date);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case HolidayFields.Name:
                        data = data.OrderByDescending(order => order.Name);
                        break;
                    case HolidayFields.Date:
                        data = data.OrderByDescending(order => order.Date);
                        break;
                }
            }
            return data;
        }

        private static HolidayFields GetFieldEnum(string FieldValue)
        {
            return (HolidayFields)Enum.Parse(typeof(HolidayFields), FieldValue);
        }
    }
}
