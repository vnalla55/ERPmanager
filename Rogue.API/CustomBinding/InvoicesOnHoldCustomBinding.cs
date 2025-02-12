using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class InvoicesOnHoldCustomBinding
    {
        public enum InvoicesOnHoldFields
        {
            InvoiceNo,
            PurchaseOrderNo,
            InvoiceAmount,
            VendorName,
            InvoiceDate,
            DueDate,
            InvoiceStatus
        }

        public static IQueryable<InvoicesOnHoldListViewModel> ApplyFiltering(this IQueryable<InvoicesOnHoldListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<InvoicesOnHoldListViewModel> ApplyFilter(IQueryable<InvoicesOnHoldListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            InvoicesOnHoldFields FilterEnum = (InvoicesOnHoldFields)Enum.Parse(typeof(InvoicesOnHoldFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case InvoicesOnHoldFields.InvoiceNo:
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
                case InvoicesOnHoldFields.PurchaseOrderNo:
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
                case InvoicesOnHoldFields.InvoiceAmount:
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
                case InvoicesOnHoldFields.VendorName:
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
                case InvoicesOnHoldFields.InvoiceDate:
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
                case InvoicesOnHoldFields.DueDate:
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
                case InvoicesOnHoldFields.InvoiceStatus:
                    string invoiceStatus = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceStatus) && o.InvoiceStatus.Contains(invoiceStatus));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceStatus) && !o.InvoiceStatus.Contains(invoiceStatus));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceStatus) && Equals(o.InvoiceStatus, invoiceStatus) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceStatus) && Equals(o.InvoiceStatus, invoiceStatus) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceStatus) && o.InvoiceStatus.StartsWith(invoiceStatus) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceStatus) && o.InvoiceStatus.EndsWith(invoiceStatus) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<InvoicesOnHoldListViewModel> ApplyPaging(this IQueryable<InvoicesOnHoldListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<InvoicesOnHoldListViewModel> ApplySorting(this IQueryable<InvoicesOnHoldListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<InvoicesOnHoldListViewModel> AddSortExpression(IQueryable<InvoicesOnHoldListViewModel> data, int sortDirection, string memberName)
        {
            InvoicesOnHoldFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case InvoicesOnHoldFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case InvoicesOnHoldFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case InvoicesOnHoldFields.InvoiceAmount:
                        data = data.OrderBy(order => order.InvoiceAmount);
                        break;
                    case InvoicesOnHoldFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case InvoicesOnHoldFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case InvoicesOnHoldFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    case InvoicesOnHoldFields.InvoiceStatus:
                        data = data.OrderBy(order => order.InvoiceStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case InvoicesOnHoldFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case InvoicesOnHoldFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case InvoicesOnHoldFields.InvoiceAmount:
                        data = data.OrderByDescending(order => order.InvoiceAmount);
                        break;
                    case InvoicesOnHoldFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case InvoicesOnHoldFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case InvoicesOnHoldFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    case InvoicesOnHoldFields.InvoiceStatus:
                        data = data.OrderByDescending(order => order.InvoiceStatus);
                        break;
                }
            }
            return data;
        }

        private static InvoicesOnHoldFields GetUserFieldEnum(string FieldValue)
        {
            return (InvoicesOnHoldFields)Enum.Parse(typeof(InvoicesOnHoldFields), FieldValue);
        }
    }
}
