using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class NewVendorItemDetailsCustomBinding
    {
        public enum NewVendorItemDetailsFields
        {
            ItemCodeName,
            ItemDescription,
            ItemCategoryName,
            ItemClassName,
            UnitOfMeasureName,
            Price,
            ApprovedStatus,
            ApprovedBy
        }

        public static IQueryable<NewVendorItemDetailsViewModel> ApplyFiltering(this IQueryable<NewVendorItemDetailsViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<NewVendorItemDetailsViewModel> ApplyFilter(IQueryable<NewVendorItemDetailsViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            NewVendorItemDetailsFields FilterEnum = (NewVendorItemDetailsFields)Enum.Parse(typeof(NewVendorItemDetailsFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case NewVendorItemDetailsFields.ItemCodeName:
                    string itemCodeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && o.ItemCodeName.Contains(itemCodeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && !o.ItemCodeName.Contains(itemCodeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && Equals(o.ItemCodeName, itemCodeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && Equals(o.ItemCodeName, itemCodeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && o.ItemCodeName.StartsWith(itemCodeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && o.ItemCodeName.EndsWith(itemCodeName) == true);
                            break;
                    }
                    break;
                case NewVendorItemDetailsFields.ItemDescription:
                    string itemDescription = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.Contains(itemDescription));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && !o.ItemDescription.Contains(itemDescription));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && Equals(o.ItemDescription, itemDescription) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && Equals(o.ItemDescription, itemDescription) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.StartsWith(itemDescription) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.EndsWith(itemDescription) == true);
                            break;
                    }
                    break;
                case NewVendorItemDetailsFields.ItemCategoryName:
                    string itemCategoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.Contains(itemCategoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && !o.ItemCategoryName.Contains(itemCategoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && Equals(o.ItemCategoryName, itemCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && Equals(o.ItemCategoryName, itemCategoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.StartsWith(itemCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.EndsWith(itemCategoryName) == true);
                            break;
                    }
                    break;
                case NewVendorItemDetailsFields.ItemClassName:
                    string itemClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && !o.ItemClassName.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName, itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName, itemClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.StartsWith(itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.EndsWith(itemClassName) == true);
                            break;
                    }
                    break;
                case NewVendorItemDetailsFields.UnitOfMeasureName:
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
                case NewVendorItemDetailsFields.Price:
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
                case NewVendorItemDetailsFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int itemUOMStatus = -1;
                    itemUOMStatus = status;
                    if (itemUOMStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<NewVendorItemDetailsViewModel> ApplyPaging(this IQueryable<NewVendorItemDetailsViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<NewVendorItemDetailsViewModel> ApplySorting(this IQueryable<NewVendorItemDetailsViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<NewVendorItemDetailsViewModel> AddSortExpression(IQueryable<NewVendorItemDetailsViewModel> data, int sortDirection, string memberName)
        {
            NewVendorItemDetailsFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case NewVendorItemDetailsFields.ItemCategoryName:
                        data = data.OrderBy(order => order.ItemCategoryName);
                        break;
                    case NewVendorItemDetailsFields.ItemClassName:
                        data = data.OrderBy(order => order.ItemClassName);
                        break;
                    case NewVendorItemDetailsFields.ItemCodeName:
                        data = data.OrderBy(order => order.ItemCodeName);
                        break;
                    case NewVendorItemDetailsFields.ItemDescription:
                        data = data.OrderBy(order => order.ItemDescription);
                        break;
                    case NewVendorItemDetailsFields.UnitOfMeasureName:
                        data = data.OrderBy(order => order.UnitOfMeasureName);
                        break;
                    case NewVendorItemDetailsFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case NewVendorItemDetailsFields.Price:
                        data = data.OrderBy(order => order.Price);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case NewVendorItemDetailsFields.ItemCategoryName:
                        data = data.OrderByDescending(order => order.ItemCategoryName);
                        break;
                    case NewVendorItemDetailsFields.ItemClassName:
                        data = data.OrderByDescending(order => order.ItemClassName);
                        break;
                    case NewVendorItemDetailsFields.ItemCodeName:
                        data = data.OrderByDescending(order => order.ItemCodeName);
                        break;
                    case NewVendorItemDetailsFields.ItemDescription:
                        data = data.OrderByDescending(order => order.ItemDescription);
                        break;
                    case NewVendorItemDetailsFields.UnitOfMeasureName:
                        data = data.OrderByDescending(order => order.UnitOfMeasureName);
                        break;
                    case NewVendorItemDetailsFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case NewVendorItemDetailsFields.Price:
                        data = data.OrderByDescending(order => order.Price);
                        break;
                }
            }
            return data;
        }

        private static NewVendorItemDetailsFields GetFieldEnum(string FieldValue)
        {
            return (NewVendorItemDetailsFields)Enum.Parse(typeof(NewVendorItemDetailsFields), FieldValue);
        }
    }
}
