using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class SalesTaxCustomBinding
    {
        public enum SalesTaxFields
        {
            SalesTaxName,
            Tax
        }

        public static IQueryable<SalesTaxViewModel> ApplyFiltering(this IQueryable<SalesTaxViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<SalesTaxViewModel> ApplyFilter(IQueryable<SalesTaxViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            SalesTaxFields FilterEnum = (SalesTaxFields)Enum.Parse(typeof(SalesTaxFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case SalesTaxFields.SalesTaxName:
                    string salesTaxName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesTaxName) && o.SalesTaxName.Contains(salesTaxName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesTaxName) && !o.SalesTaxName.Contains(salesTaxName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesTaxName) && Equals(o.SalesTaxName, salesTaxName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesTaxName) && Equals(o.SalesTaxName, salesTaxName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesTaxName) && o.SalesTaxName.StartsWith(salesTaxName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesTaxName) && o.SalesTaxName.EndsWith(salesTaxName) == true);
                            break;
                    }
                    break;
                case SalesTaxFields.Tax:
                    decimal tax = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Tax == tax);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Tax > tax);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Tax >= tax);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Tax < tax);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Tax <= tax);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Tax != tax);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<SalesTaxViewModel> ApplyPaging(this IQueryable<SalesTaxViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<SalesTaxViewModel> ApplySorting(this IQueryable<SalesTaxViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<SalesTaxViewModel> AddSortExpression(IQueryable<SalesTaxViewModel> data, int sortDirection, string memberName)
        {
            SalesTaxFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case SalesTaxFields.SalesTaxName:
                        data = data.OrderBy(order => order.SalesTaxName);
                        break;
                    case SalesTaxFields.Tax:
                        data = data.OrderBy(order => order.Tax);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case SalesTaxFields.SalesTaxName:
                        data = data.OrderByDescending(order => order.SalesTaxName);
                        break;
                    case SalesTaxFields.Tax:
                        data = data.OrderByDescending(order => order.Tax);
                        break;
                }
            }
            return data;
        }

        private static SalesTaxFields GetFieldEnum(string FieldValue)
        {
            return (SalesTaxFields)Enum.Parse(typeof(SalesTaxFields), FieldValue);
        }
    }
}
