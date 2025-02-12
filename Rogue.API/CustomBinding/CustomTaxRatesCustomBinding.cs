using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class CustomTaxRatesCustomBinding
    {
        public enum CustomTaxRatesFields
        {
            CustomTaxName,
            StateAgencyName,
            TaxDepartmentName,
            TaxPercentage
        }

        public static IQueryable<CustomTaxRatesViewModel> ApplyFiltering(this IQueryable<CustomTaxRatesViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<CustomTaxRatesViewModel> ApplyFilter(IQueryable<CustomTaxRatesViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            CustomTaxRatesFields FilterEnum = (CustomTaxRatesFields)Enum.Parse(typeof(CustomTaxRatesFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case CustomTaxRatesFields.CustomTaxName:
                    string customTaxName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomTaxName) && o.CustomTaxName.Contains(customTaxName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomTaxName) && !o.CustomTaxName.Contains(customTaxName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomTaxName) && Equals(o.CustomTaxName, customTaxName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomTaxName) && Equals(o.CustomTaxName, customTaxName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomTaxName) && o.CustomTaxName.StartsWith(customTaxName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomTaxName) && o.CustomTaxName.EndsWith(customTaxName) == true);
                            break;
                    }
                    break;
                case CustomTaxRatesFields.StateAgencyName:
                    string stateAgencyName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgencyName) && o.StateAgencyName.Contains(stateAgencyName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgencyName) && !o.StateAgencyName.Contains(stateAgencyName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgencyName) && Equals(o.StateAgencyName, stateAgencyName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgencyName) && Equals(o.StateAgencyName, stateAgencyName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgencyName) && o.StateAgencyName.StartsWith(stateAgencyName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgencyName) && o.StateAgencyName.EndsWith(stateAgencyName) == true);
                            break;
                    }
                    break;
                case CustomTaxRatesFields.TaxDepartmentName:
                    string taxDepartmentName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && o.TaxDepartmentName.Contains(taxDepartmentName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && !o.TaxDepartmentName.Contains(taxDepartmentName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && Equals(o.TaxDepartmentName, taxDepartmentName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && Equals(o.TaxDepartmentName, taxDepartmentName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && o.TaxDepartmentName.StartsWith(taxDepartmentName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && o.TaxDepartmentName.EndsWith(taxDepartmentName) == true);
                            break;
                    }
                    break;
                case CustomTaxRatesFields.TaxPercentage:
                    decimal totalPrice = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TaxPercentage == totalPrice);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TaxPercentage > totalPrice);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TaxPercentage >= totalPrice);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TaxPercentage < totalPrice);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TaxPercentage <= totalPrice);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TaxPercentage != totalPrice);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<CustomTaxRatesViewModel> ApplyPaging(this IQueryable<CustomTaxRatesViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<CustomTaxRatesViewModel> ApplySorting(this IQueryable<CustomTaxRatesViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<CustomTaxRatesViewModel> AddSortExpression(IQueryable<CustomTaxRatesViewModel> data, int sortDirection, string memberName)
        {
            CustomTaxRatesFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case CustomTaxRatesFields.CustomTaxName:
                        data = data.OrderBy(order => order.CustomTaxName);
                        break;
                    case CustomTaxRatesFields.StateAgencyName:
                        data = data.OrderBy(order => order.StateAgencyName);
                        break;
                    case CustomTaxRatesFields.TaxDepartmentName:
                        data = data.OrderBy(order => order.TaxDepartmentName);
                        break;
                    case CustomTaxRatesFields.TaxPercentage:
                        data = data.OrderBy(order => order.TaxPercentage);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case CustomTaxRatesFields.CustomTaxName:
                        data = data.OrderByDescending(order => order.CustomTaxName);
                        break;
                    case CustomTaxRatesFields.StateAgencyName:
                        data = data.OrderByDescending(order => order.StateAgencyName);
                        break;
                    case CustomTaxRatesFields.TaxDepartmentName:
                        data = data.OrderByDescending(order => order.TaxDepartmentName);
                        break;
                    case CustomTaxRatesFields.TaxPercentage:
                        data = data.OrderByDescending(order => order.TaxPercentage);
                        break;
                }
            }
            return data;
        }

        private static CustomTaxRatesFields GetFieldEnum(string FieldValue)
        {
            return (CustomTaxRatesFields)Enum.Parse(typeof(CustomTaxRatesFields), FieldValue);
        }

    }
}
