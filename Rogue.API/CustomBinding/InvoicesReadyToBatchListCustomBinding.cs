using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class InvoicesReadyToBatchListCustomBinding
    {
        public enum InvoicesReadyToBatchFields
        {
            InvoiceNo,
            PurchaseOrderNo,
            InvoiceAmount,
            VendorName,
            InvoiceDate,
            DueDate,
            InvoiceStatus
        }

        public static IQueryable<InvoicesReadyToBatchListViewModel> ApplyFiltering(this IQueryable<InvoicesReadyToBatchListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<InvoicesReadyToBatchListViewModel> ApplyFilter(IQueryable<InvoicesReadyToBatchListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            InvoicesReadyToBatchFields FilterEnum = (InvoicesReadyToBatchFields)Enum.Parse(typeof(InvoicesReadyToBatchFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case InvoicesReadyToBatchFields.InvoiceNo:
                    string billableName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && !o.InvoiceNo.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, billableName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, billableName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.StartsWith(billableName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.EndsWith(billableName) == true);
                            break;
                    }
                    break;
                case InvoicesReadyToBatchFields.PurchaseOrderNo:
                    string purchaseOrderNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && !o.PurchaseOrderNo.Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, purchaseOrderNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.StartsWith(purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.EndsWith(purchaseOrderNo) == true);
                            break;
                    }
                    break;
                case InvoicesReadyToBatchFields.InvoiceAmount:
                    decimal invoiceAmount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceAmount == invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceAmount > invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceAmount >= invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceAmount < invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceAmount <= invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceAmount != invoiceAmount);
                            break;
                    }
                    break;
                case InvoicesReadyToBatchFields.VendorName:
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
                case InvoicesReadyToBatchFields.InvoiceDate:
                    DateTime requestDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.InvoiceDate, requestDate) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.InvoiceDate, requestDate) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceDate.Date > requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.Date >= requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceDate.Date < requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.Date <= requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.InvoiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.InvoiceDate != null);
                            break;
                    }
                    break;
                case InvoicesReadyToBatchFields.DueDate:
                    DateTime serviceDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.DueDate.Date, serviceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.DueDate.Date, serviceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.DueDate.Date > serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.DueDate.Date >= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.DueDate.Date < serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.DueDate.Date <= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.DueDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate != null);
                            break;
                    }
                    break;

            }
            return source;
        }

        public static IQueryable<InvoicesReadyToBatchListViewModel> ApplyPaging(this IQueryable<InvoicesReadyToBatchListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<InvoicesReadyToBatchListViewModel> ApplySorting(this IQueryable<InvoicesReadyToBatchListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<InvoicesReadyToBatchListViewModel> AddSortExpression(IQueryable<InvoicesReadyToBatchListViewModel> data, int sortDirection, string memberName)
        {
            InvoicesReadyToBatchFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case InvoicesReadyToBatchFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case InvoicesReadyToBatchFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case InvoicesReadyToBatchFields.InvoiceAmount:
                        data = data.OrderBy(order => order.InvoiceAmount);
                        break;
                    case InvoicesReadyToBatchFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case InvoicesReadyToBatchFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case InvoicesReadyToBatchFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case InvoicesReadyToBatchFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case InvoicesReadyToBatchFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case InvoicesReadyToBatchFields.InvoiceAmount:
                        data = data.OrderByDescending(order => order.InvoiceAmount);
                        break;
                    case InvoicesReadyToBatchFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case InvoicesReadyToBatchFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case InvoicesReadyToBatchFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                }
            }
            return data;
        }

        private static InvoicesReadyToBatchFields GetUserFieldEnum(string FieldValue)
        {
            return (InvoicesReadyToBatchFields)Enum.Parse(typeof(InvoicesReadyToBatchFields), FieldValue);
        }
    }
}
