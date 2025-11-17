using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class UOMforCustomerAndVendorCustomBinding
    {
        public enum UOMforCustomerAndVendorFields
        {
            MeasureTypeName,
            BaseUnitName,
            UnitOfMeasureName,
            NoOfBaseUnitOfMeasure,
            PriceListType,
            CustomerOrVendorName,
            ApprovedStatusText,
            ApprovedStatus,
            ApprovedBy,
            RejectReason,
        }

        public static IQueryable<UOMforCustomerAndVendorListViewModel> ApplyFiltering(this IQueryable<UOMforCustomerAndVendorListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<UOMforCustomerAndVendorListViewModel> ApplyFilter(IQueryable<UOMforCustomerAndVendorListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            UOMforCustomerAndVendorFields FilterEnum = (UOMforCustomerAndVendorFields)Enum.Parse(typeof(UOMforCustomerAndVendorFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case UOMforCustomerAndVendorFields.MeasureTypeName:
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
                case UOMforCustomerAndVendorFields.BaseUnitName:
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
                case UOMforCustomerAndVendorFields.UnitOfMeasureName:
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
                case UOMforCustomerAndVendorFields.NoOfBaseUnitOfMeasure:
                    int noOfBaseUOM = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.NoOfBaseUnitOfMeasure == noOfBaseUOM);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.NoOfBaseUnitOfMeasure > noOfBaseUOM);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.NoOfBaseUnitOfMeasure >= noOfBaseUOM);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.NoOfBaseUnitOfMeasure < noOfBaseUOM);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.NoOfBaseUnitOfMeasure <= noOfBaseUOM);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.NoOfBaseUnitOfMeasure != noOfBaseUOM);
                            break;
                    }
                    break;
                case UOMforCustomerAndVendorFields.PriceListType:
                    string priceListType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PriceListType) && o.PriceListType.Contains(priceListType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PriceListType) && !o.PriceListType.Contains(priceListType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PriceListType) && Equals(o.PriceListType, priceListType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PriceListType) && Equals(o.PriceListType, priceListType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PriceListType) && o.PriceListType.StartsWith(priceListType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PriceListType) && o.PriceListType.EndsWith(priceListType) == true);
                            break;
                    }
                    break;
                case UOMforCustomerAndVendorFields.CustomerOrVendorName:
                    string customerOrVendorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerOrVendorName) && o.CustomerOrVendorName.Contains(customerOrVendorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerOrVendorName) && !o.CustomerOrVendorName.Contains(customerOrVendorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerOrVendorName) && Equals(o.CustomerOrVendorName, customerOrVendorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerOrVendorName) && Equals(o.CustomerOrVendorName, customerOrVendorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerOrVendorName) && o.CustomerOrVendorName.StartsWith(customerOrVendorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerOrVendorName) && o.CustomerOrVendorName.EndsWith(customerOrVendorName) == true);
                            break;
                    }
                    break;
                case UOMforCustomerAndVendorFields.ApprovedStatusText:
                    string approvedStatusText = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && o.ApprovedStatusText.Contains(approvedStatusText));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && !o.ApprovedStatusText.Contains(approvedStatusText));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && Equals(o.ApprovedStatusText, approvedStatusText) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && Equals(o.ApprovedStatusText, approvedStatusText) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && o.ApprovedStatusText.StartsWith(approvedStatusText) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedStatusText) && o.ApprovedStatusText.EndsWith(approvedStatusText) == true);
                            break;
                    }
                    break;
                case UOMforCustomerAndVendorFields.ApprovedBy:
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
                case UOMforCustomerAndVendorFields.RejectReason:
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
                case UOMforCustomerAndVendorFields.ApprovedStatus:
                    int approvedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int uomcvStatus = -1;
                    uomcvStatus = approvedStatus;
                    if (uomcvStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedStatus);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<UOMforCustomerAndVendorListViewModel> ApplyPaging(this IQueryable<UOMforCustomerAndVendorListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<UOMforCustomerAndVendorListViewModel> ApplySorting(this IQueryable<UOMforCustomerAndVendorListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<UOMforCustomerAndVendorListViewModel> AddSortExpression(IQueryable<UOMforCustomerAndVendorListViewModel> data, int sortDirection, string memberName)
        {
            UOMforCustomerAndVendorFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case UOMforCustomerAndVendorFields.MeasureTypeName:
                        data = data.OrderBy(order => order.MeasureTypeName);
                        break;
                    case UOMforCustomerAndVendorFields.BaseUnitName:
                        data = data.OrderBy(order => order.BaseUnitName);
                        break;
                    case UOMforCustomerAndVendorFields.UnitOfMeasureName:
                        data = data.OrderBy(order => order.UnitOfMeasureName);
                        break;
                    case UOMforCustomerAndVendorFields.PriceListType:
                        data = data.OrderBy(order => order.PriceListType);
                        break;
                    case UOMforCustomerAndVendorFields.NoOfBaseUnitOfMeasure:
                        data = data.OrderBy(order => order.NoOfBaseUnitOfMeasure);
                        break;
                    case UOMforCustomerAndVendorFields.CustomerOrVendorName:
                        data = data.OrderBy(order => order.CustomerOrVendorName);
                        break;
                    case UOMforCustomerAndVendorFields.ApprovedStatusText:
                        data = data.OrderBy(order => order.ApprovedStatusText);
                        break;
                    case UOMforCustomerAndVendorFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case UOMforCustomerAndVendorFields.RejectReason:
                        data = data.OrderBy(order => order.RejectReason);
                        break;
                    case UOMforCustomerAndVendorFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case UOMforCustomerAndVendorFields.MeasureTypeName:
                        data = data.OrderByDescending(order => order.MeasureTypeName);
                        break;
                    case UOMforCustomerAndVendorFields.BaseUnitName:
                        data = data.OrderByDescending(order => order.BaseUnitName);
                        break;
                    case UOMforCustomerAndVendorFields.UnitOfMeasureName:
                        data = data.OrderByDescending(order => order.UnitOfMeasureName);
                        break;
                    case UOMforCustomerAndVendorFields.PriceListType:
                        data = data.OrderByDescending(order => order.PriceListType);
                        break;
                    case UOMforCustomerAndVendorFields.NoOfBaseUnitOfMeasure:
                        data = data.OrderByDescending(order => order.NoOfBaseUnitOfMeasure);
                        break;
                    case UOMforCustomerAndVendorFields.CustomerOrVendorName:
                        data = data.OrderByDescending(order => order.CustomerOrVendorName);
                        break;
                    case UOMforCustomerAndVendorFields.ApprovedStatusText:
                        data = data.OrderByDescending(order => order.ApprovedStatusText);
                        break;
                    case UOMforCustomerAndVendorFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case UOMforCustomerAndVendorFields.RejectReason:
                        data = data.OrderByDescending(order => order.RejectReason);
                        break;
                    case UOMforCustomerAndVendorFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static UOMforCustomerAndVendorFields GetFieldEnum(string FieldValue)
        {
            return (UOMforCustomerAndVendorFields)Enum.Parse(typeof(UOMforCustomerAndVendorFields), FieldValue);
        }
    }
}
