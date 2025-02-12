using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Rogue.API.CustomBinding
{
    public static class ItemPriceCostInfoCustomBinding
    {
        public enum PriceCostInfoFields
        {
            VendorName,
            Price,
            UnitOfMeasureName,
        }

        public static IQueryable<ItemPriceCostInfoViewModel> ApplyFiltering(this IQueryable<ItemPriceCostInfoViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ItemPriceCostInfoViewModel> ApplyFilter(IQueryable<ItemPriceCostInfoViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PriceCostInfoFields FilterEnum = (PriceCostInfoFields)Enum.Parse(typeof(PriceCostInfoFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case PriceCostInfoFields.VendorName:
                    string vendorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.Contains(vendorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && !o.VendorName.Contains(vendorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, vendorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, vendorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.StartsWith(vendorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.EndsWith(vendorName) == true);
                            break;
                    }
                    break;
                case PriceCostInfoFields.Price:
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
                case PriceCostInfoFields.UnitOfMeasureName:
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
            }
            return source;
        }

        public static IQueryable<ItemPriceCostInfoViewModel> ApplyPaging(this IQueryable<ItemPriceCostInfoViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ItemPriceCostInfoViewModel> ApplySorting(this IQueryable<ItemPriceCostInfoViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ItemPriceCostInfoViewModel> AddSortExpression(IQueryable<ItemPriceCostInfoViewModel> data, int sortDirection, string memberName)
        {
            PriceCostInfoFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PriceCostInfoFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case PriceCostInfoFields.UnitOfMeasureName:
                        data = data.OrderBy(order => order.UnitOfMeasureName);
                        break;
                    case PriceCostInfoFields.Price:
                        data = data.OrderBy(order => order.Price);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PriceCostInfoFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case PriceCostInfoFields.UnitOfMeasureName:
                        data = data.OrderByDescending(order => order.UnitOfMeasureName);
                        break;
                    case PriceCostInfoFields.Price:
                        data = data.OrderByDescending(order => order.Price);
                        break;
                }
            }
            return data;
        }

        private static PriceCostInfoFields GetUserFieldEnum(string FieldValue)
        {
            return (PriceCostInfoFields)Enum.Parse(typeof(PriceCostInfoFields), FieldValue);
        }
    }
}
