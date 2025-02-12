using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class UnitOfMeasureTypeCustomBinding
    {
        public enum UnitOfMeasureTypeFields
        {
            MeasureTypeName
        }

        public static IQueryable<UnitOfMeasureTypeViewModel> ApplyFiltering(this IQueryable<UnitOfMeasureTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<UnitOfMeasureTypeViewModel> ApplyFilter(IQueryable<UnitOfMeasureTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            UnitOfMeasureTypeFields FilterEnum = (UnitOfMeasureTypeFields)Enum.Parse(typeof(UnitOfMeasureTypeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case UnitOfMeasureTypeFields.MeasureTypeName:
                    string measureTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && o.MeasureTypeName.Contains(measureTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && !o.MeasureTypeName.Contains(measureTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && Equals(o.MeasureTypeName, measureTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && Equals(o.MeasureTypeName, measureTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && o.MeasureTypeName.StartsWith(measureTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.MeasureTypeName) && o.MeasureTypeName.EndsWith(measureTypeName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<UnitOfMeasureTypeViewModel> ApplyPaging(this IQueryable<UnitOfMeasureTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<UnitOfMeasureTypeViewModel> ApplySorting(this IQueryable<UnitOfMeasureTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<UnitOfMeasureTypeViewModel> AddSortExpression(IQueryable<UnitOfMeasureTypeViewModel> data, int sortDirection, string memberName)
        {
            UnitOfMeasureTypeFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case UnitOfMeasureTypeFields.MeasureTypeName:
                        data = data.OrderBy(order => order.MeasureTypeName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case UnitOfMeasureTypeFields.MeasureTypeName:
                        data = data.OrderByDescending(order => order.MeasureTypeName);
                        break;
                }
            }
            return data;
        }

        private static UnitOfMeasureTypeFields GetFieldEnum(string FieldValue)
        {
            return (UnitOfMeasureTypeFields)Enum.Parse(typeof(UnitOfMeasureTypeFields), FieldValue);
        }
    }
}
