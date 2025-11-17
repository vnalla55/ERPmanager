using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class BaseUnitOfMeasureCustomBinding
    {
        public enum BaseUnitOfMeasureFields
        {
            BaseUnitName,
            MeasureTypeName
        }

        public static IQueryable<BaseUnitOfMeasureViewModel> ApplyFiltering(this IQueryable<BaseUnitOfMeasureViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<BaseUnitOfMeasureViewModel> ApplyFilter(IQueryable<BaseUnitOfMeasureViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            BaseUnitOfMeasureFields FilterEnum = (BaseUnitOfMeasureFields)Enum.Parse(typeof(BaseUnitOfMeasureFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case BaseUnitOfMeasureFields.BaseUnitName:
                    string baseUnitName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitName) && o.BaseUnitName.Contains(baseUnitName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitName) && !o.BaseUnitName.Contains(baseUnitName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitName) && Equals(o.BaseUnitName, baseUnitName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitName) && Equals(o.BaseUnitName, baseUnitName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitName) && o.BaseUnitName.StartsWith(baseUnitName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BaseUnitName) && o.BaseUnitName.EndsWith(baseUnitName) == true);
                            break;
                    }
                    break;
                case BaseUnitOfMeasureFields.MeasureTypeName:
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

        public static IQueryable<BaseUnitOfMeasureViewModel> ApplyPaging(this IQueryable<BaseUnitOfMeasureViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<BaseUnitOfMeasureViewModel> ApplySorting(this IQueryable<BaseUnitOfMeasureViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<BaseUnitOfMeasureViewModel> AddSortExpression(IQueryable<BaseUnitOfMeasureViewModel> data, int sortDirection, string memberName)
        {
            BaseUnitOfMeasureFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case BaseUnitOfMeasureFields.BaseUnitName:
                        data = data.OrderBy(order => order.BaseUnitName);
                        break;
                    case BaseUnitOfMeasureFields.MeasureTypeName:
                        data = data.OrderBy(order => order.MeasureTypeName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case BaseUnitOfMeasureFields.BaseUnitName:
                        data = data.OrderByDescending(order => order.BaseUnitName);
                        break;
                    case BaseUnitOfMeasureFields.MeasureTypeName:
                        data = data.OrderByDescending(order => order.MeasureTypeName);
                        break;
                }
            }
            return data;
        }

        private static BaseUnitOfMeasureFields GetFieldEnum(string FieldValue)
        {
            return (BaseUnitOfMeasureFields)Enum.Parse(typeof(BaseUnitOfMeasureFields), FieldValue);
        }
    }
}
