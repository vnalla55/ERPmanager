using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class TaxCustomBinding
    {
        public enum TaxFields
        {
            TaxName
        }

        public static IQueryable<TaxMasterViewModel> ApplyFiltering(this IQueryable<TaxMasterViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<TaxMasterViewModel> ApplyFilter(IQueryable<TaxMasterViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            TaxFields FilterEnum = (TaxFields)Enum.Parse(typeof(TaxFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case TaxFields.TaxName:
                    string taxName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxName) && o.TaxName.Contains(taxName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxName) && !o.TaxName.Contains(taxName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxName) && Equals(o.TaxName, taxName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxName) && Equals(o.TaxName, taxName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxName) && o.TaxName.StartsWith(taxName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxName) && o.TaxName.EndsWith(taxName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<TaxMasterViewModel> ApplyPaging(this IQueryable<TaxMasterViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<TaxMasterViewModel> ApplySorting(this IQueryable<TaxMasterViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<TaxMasterViewModel> AddSortExpression(IQueryable<TaxMasterViewModel> data, int sortDirection, string memberName)
        {
            TaxFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case TaxFields.TaxName:
                        data = data.OrderBy(order => order.TaxName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case TaxFields.TaxName:
                        data = data.OrderByDescending(order => order.TaxName);
                        break;
                }
            }
            return data;
        }

        private static TaxFields GetFieldEnum(string FieldValue)
        {
            return (TaxFields)Enum.Parse(typeof(TaxFields), FieldValue);
        }
    }
}
