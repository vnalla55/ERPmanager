using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Rogue.API.CustomBinding
{
    public static class CustomerPriceSheetDetailCustomBinding
    {
        public enum CustomerPriceSheetDetailFields
        {
            CustomerName,
            UnitOfMeasureName,
            Price,
            Taxable,
            Status,
        }

        public static IQueryable<CustomerPriceSheetDetailViewModel> ApplyFiltering(this IQueryable<CustomerPriceSheetDetailViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<CustomerPriceSheetDetailViewModel> ApplyFilter(IQueryable<CustomerPriceSheetDetailViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            CustomerPriceSheetDetailFields FilterEnum = (CustomerPriceSheetDetailFields)Enum.Parse(typeof(CustomerPriceSheetDetailFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case CustomerPriceSheetDetailFields.CustomerName:
                    string CustomerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.Contains(CustomerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.Contains(CustomerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, CustomerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, CustomerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(CustomerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(CustomerName) == true);
                            break;
                    }
                    break;
                case CustomerPriceSheetDetailFields.Price:
                    decimal price = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Price == price);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Price > price);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Price >= price);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Price < price);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Price <= price);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Price != price);
                            break;
                    }
                    break;
                case CustomerPriceSheetDetailFields.UnitOfMeasureName:
                    string unitOfMeasureName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.Contains(unitOfMeasureName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && !o.UnitOfMeasureName.Contains(unitOfMeasureName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && Equals(o.UnitOfMeasureName, unitOfMeasureName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && Equals(o.UnitOfMeasureName, unitOfMeasureName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.StartsWith(unitOfMeasureName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.EndsWith(unitOfMeasureName) == true);
                            break;
                    }
                    break;
                case CustomerPriceSheetDetailFields.Taxable:
                    string Taxable = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && o.Taxable.Contains(Taxable));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && !o.Taxable.Contains(Taxable));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && Equals(o.Taxable, Taxable) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && Equals(o.Taxable, Taxable) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && o.Taxable.StartsWith(Taxable) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && o.Taxable.EndsWith(Taxable) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<CustomerPriceSheetDetailViewModel> ApplyPaging(this IQueryable<CustomerPriceSheetDetailViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<CustomerPriceSheetDetailViewModel> ApplySorting(this IQueryable<CustomerPriceSheetDetailViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<CustomerPriceSheetDetailViewModel> AddSortExpression(IQueryable<CustomerPriceSheetDetailViewModel> data, int sortDirection, string memberName)
        {
            CustomerPriceSheetDetailFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case CustomerPriceSheetDetailFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case CustomerPriceSheetDetailFields.UnitOfMeasureName:
                        data = data.OrderBy(order => order.UnitOfMeasureName);
                        break;
                    case CustomerPriceSheetDetailFields.Price:
                        data = data.OrderBy(order => order.Price);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case CustomerPriceSheetDetailFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case CustomerPriceSheetDetailFields.UnitOfMeasureName:
                        data = data.OrderByDescending(order => order.UnitOfMeasureName);
                        break;
                    case CustomerPriceSheetDetailFields.Price:
                        data = data.OrderByDescending(order => order.Price);
                        break;
                }
            }
            return data;
        }

        private static CustomerPriceSheetDetailFields GetUserFieldEnum(string FieldValue)
        {
            return (CustomerPriceSheetDetailFields)Enum.Parse(typeof(CustomerPriceSheetDetailFields), FieldValue);
        }
    }
}
