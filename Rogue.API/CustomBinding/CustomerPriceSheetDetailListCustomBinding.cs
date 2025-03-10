using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class CustomerPriceSheetDetailListCustomBinding
    {
        public enum CustomerPriceSheetDetailFields
        {
            ItemName,
            ItemDescription,
            UnitOfMeasureName,
            Price,
            NewPrice,
            Taxable,
            ApprovedStatus,
            ApprovedBy,
            RejectReason
        }

        public static IQueryable<CustomerPriceSheetDetailListViewModel> ApplyFiltering(this IQueryable<CustomerPriceSheetDetailListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<CustomerPriceSheetDetailListViewModel> ApplyFilter(IQueryable<CustomerPriceSheetDetailListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            CustomerPriceSheetDetailFields FilterEnum = (CustomerPriceSheetDetailFields)Enum.Parse(typeof(CustomerPriceSheetDetailFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case CustomerPriceSheetDetailFields.ItemName:
                    string itemName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.Contains(itemName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && !o.ItemName.Contains(itemName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && Equals(o.ItemName, itemName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && Equals(o.ItemName, itemName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.StartsWith(itemName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.EndsWith(itemName) == true);
                            break;
                    }
                    break;
                case CustomerPriceSheetDetailFields.ItemDescription:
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
                    string taxable = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && o.Taxable.Contains(taxable));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && !o.Taxable.Contains(taxable));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && Equals(o.Taxable, taxable) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && Equals(o.Taxable, taxable) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && o.Taxable.StartsWith(taxable) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Taxable) && o.Taxable.EndsWith(taxable) == true);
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
                case CustomerPriceSheetDetailFields.NewPrice:
                    decimal newprice = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.NewPrice == newprice);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.NewPrice > newprice);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.NewPrice >= newprice);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.NewPrice < newprice);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.NewPrice <= newprice);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.NewPrice != newprice);
                            break;
                    }
                    break;
                case CustomerPriceSheetDetailFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int afeStatus = -1;
                    afeStatus = status;
                    if (afeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
                case CustomerPriceSheetDetailFields.ApprovedBy:
                    string approvedBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.Contains(approvedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && !o.ApprovedBy.Contains(approvedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, approvedBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, approvedBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.StartsWith(approvedBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.EndsWith(approvedBy) == true);
                            break;
                    }
                    break;
                case CustomerPriceSheetDetailFields.RejectReason:
                    string rejectReason = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RejectReason) && o.RejectReason.Contains(rejectReason));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RejectReason) && !o.RejectReason.Contains(rejectReason));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RejectReason) && Equals(o.RejectReason, rejectReason) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RejectReason) && Equals(o.RejectReason, rejectReason) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RejectReason) && o.RejectReason.StartsWith(rejectReason) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RejectReason) && o.RejectReason.EndsWith(rejectReason) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<CustomerPriceSheetDetailListViewModel> ApplyPaging(this IQueryable<CustomerPriceSheetDetailListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<CustomerPriceSheetDetailListViewModel> ApplySorting(this IQueryable<CustomerPriceSheetDetailListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<CustomerPriceSheetDetailListViewModel> AddSortExpression(IQueryable<CustomerPriceSheetDetailListViewModel> data, int sortDirection, string memberName)
        {
            CustomerPriceSheetDetailFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case CustomerPriceSheetDetailFields.ItemName:
                        data = data.OrderBy(order => order.ItemName);
                        break;
                    case CustomerPriceSheetDetailFields.ItemDescription:
                        data = data.OrderBy(order => order.ItemDescription);
                        break;
                    case CustomerPriceSheetDetailFields.UnitOfMeasureName:
                        data = data.OrderBy(order => order.UnitOfMeasureName);
                        break;
                    case CustomerPriceSheetDetailFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case CustomerPriceSheetDetailFields.Price:
                        data = data.OrderBy(order => order.Price);
                        break;
                    case CustomerPriceSheetDetailFields.NewPrice:
                        data = data.OrderBy(order => order.NewPrice);
                        break;
                    case CustomerPriceSheetDetailFields.Taxable:
                        data = data.OrderBy(order => order.Taxable);
                        break;
                    case CustomerPriceSheetDetailFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case CustomerPriceSheetDetailFields.RejectReason:
                        data = data.OrderBy(order => order.RejectReason);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case CustomerPriceSheetDetailFields.ItemName:
                        data = data.OrderByDescending(order => order.ItemName);
                        break;
                    case CustomerPriceSheetDetailFields.ItemDescription:
                        data = data.OrderByDescending(order => order.ItemDescription);
                        break;
                    case CustomerPriceSheetDetailFields.UnitOfMeasureName:
                        data = data.OrderByDescending(order => order.UnitOfMeasureName);
                        break;
                    case CustomerPriceSheetDetailFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case CustomerPriceSheetDetailFields.Price:
                        data = data.OrderByDescending(order => order.Price);
                        break;
                    case CustomerPriceSheetDetailFields.NewPrice:
                        data = data.OrderByDescending(order => order.NewPrice);
                        break;
                    case CustomerPriceSheetDetailFields.Taxable:
                        data = data.OrderByDescending(order => order.Taxable);
                        break;
                    case CustomerPriceSheetDetailFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case CustomerPriceSheetDetailFields.RejectReason:
                        data = data.OrderByDescending(order => order.RejectReason);
                        break;
                }
            }
            return data;
        }

        private static CustomerPriceSheetDetailFields GetFieldEnum(string FieldValue)
        {
            return (CustomerPriceSheetDetailFields)Enum.Parse(typeof(CustomerPriceSheetDetailFields), FieldValue);
        }
    }
}
