using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class VendorPOInvoicesCustomBinding
    {
        public enum VendorPOInvoicesFields
        {
            PurchaseOrderNo,
            InvoiceNo,
            InvoiceDate,
            DueDate,
            InvoiceAmount,
            PaymentMethod,
            ReceiptDate,
            ClearDate,
            InvoiceApprovedStatus
        }

        public static IQueryable<VendorPOInvoicesViewModelList> ApplyFiltering(this IQueryable<VendorPOInvoicesViewModelList> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<VendorPOInvoicesViewModelList> ApplyFilter(IQueryable<VendorPOInvoicesViewModelList> source, FilterDescriptorModel filterDescriptor)
        {
            VendorPOInvoicesFields filterEnum = (VendorPOInvoicesFields)Enum.Parse(typeof(VendorPOInvoicesFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case VendorPOInvoicesFields.InvoiceNo:
                    string invoiceNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.Contains(invoiceNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && !o.InvoiceNo.Contains(invoiceNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, invoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, invoiceNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.StartsWith(invoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.EndsWith(invoiceNo) == true);
                            break;
                    }
                    break;
                case VendorPOInvoicesFields.PurchaseOrderNo:
                    string PONo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.Contains(PONo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && !o.PurchaseOrderNo.Contains(PONo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, PONo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, PONo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.StartsWith(PONo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.EndsWith(PONo) == true);
                            break;
                    }
                    break;
                case VendorPOInvoicesFields.InvoiceDate:
                    DateTime invoiceDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.InvoiceDate.Date, invoiceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.InvoiceDate.Date, invoiceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceDate.Date > invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.Date >= invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceDate.Date < invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.Date <= invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.InvoiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.InvoiceDate != null);
                            break;
                    }
                    break;
                case VendorPOInvoicesFields.DueDate:
                    DateTime dueDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.DueDate.Date, dueDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.DueDate.Date, dueDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.DueDate.Date > dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.DueDate.Date >= dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.DueDate.Date < dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.DueDate.Date <= dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.DueDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate != null);
                            break;
                    }
                    break;
                case VendorPOInvoicesFields.InvoiceAmount:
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
                case VendorPOInvoicesFields.PaymentMethod:
                    string PaymentMethod = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethod) && o.PaymentMethod.Contains(PaymentMethod));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethod) && !o.PaymentMethod.Contains(PaymentMethod));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethod) && Equals(o.PaymentMethod, PaymentMethod) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethod) && Equals(o.PaymentMethod, PaymentMethod) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethod) && o.PaymentMethod.StartsWith(PaymentMethod) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethod) && o.PaymentMethod.EndsWith(PaymentMethod) == true);
                            break;
                    }
                    break;
                case VendorPOInvoicesFields.ReceiptDate:
                    DateTime ReceiptDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.ReceiptDate.HasValue && Equals(o.ReceiptDate.Value.Date, ReceiptDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.ReceiptDate.HasValue && Equals(o.ReceiptDate.Value.Date, ReceiptDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ReceiptDate.HasValue && o.ReceiptDate.Value.Date > ReceiptDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ReceiptDate.HasValue && o.ReceiptDate.Value.Date >= ReceiptDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ReceiptDate.HasValue && o.ReceiptDate.Value.Date < ReceiptDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ReceiptDate.HasValue && o.ReceiptDate.Value.Date <= ReceiptDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ReceiptDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ReceiptDate != null);
                            break;
                    }
                    break;
                case VendorPOInvoicesFields.ClearDate:
                    DateTime ClearDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.ClearDate.HasValue && Equals(o.ClearDate.Value.Date, ClearDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.ClearDate.HasValue && Equals(o.ClearDate.Value.Date, ClearDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ClearDate.HasValue && o.ClearDate.Value.Date > ClearDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ClearDate.HasValue && o.ClearDate.Value.Date >= ClearDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ClearDate.HasValue && o.ClearDate.Value.Date < ClearDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ClearDate.HasValue && o.ClearDate.Value.Date <= ClearDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ClearDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ClearDate != null);
                            break;
                    }
                    break;
                case VendorPOInvoicesFields.InvoiceApprovedStatus:
                    int invoiceApprovedStatus = Convert.ToInt32(filterDescriptor.Value);
                    int vendorStatus = -1;
                    vendorStatus = invoiceApprovedStatus;
                    if (vendorStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.InvoiceApprovedStatus == invoiceApprovedStatus);
                                break;
                        }
                    break;

            }
            return source;
        }

        public static IQueryable<VendorPOInvoicesViewModelList> ApplyPaging(this IQueryable<VendorPOInvoicesViewModelList> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<VendorPOInvoicesViewModelList> ApplySorting(this IQueryable<VendorPOInvoicesViewModelList> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<VendorPOInvoicesViewModelList> AddSortExpression(IQueryable<VendorPOInvoicesViewModelList> data, int sortDirection, string memberName)
        {
            VendorPOInvoicesFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case VendorPOInvoicesFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case VendorPOInvoicesFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case VendorPOInvoicesFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case VendorPOInvoicesFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    case VendorPOInvoicesFields.InvoiceAmount:
                        data = data.OrderBy(order => order.InvoiceAmount);
                        break;
                    case VendorPOInvoicesFields.PaymentMethod:
                        data = data.OrderBy(order => order.PaymentMethod);
                        break;
                    case VendorPOInvoicesFields.ReceiptDate:
                        data = data.OrderBy(order => order.ReceiptDate);
                        break;
                    case VendorPOInvoicesFields.ClearDate:
                        data = data.OrderBy(order => order.ClearDate);
                        break;
                    case VendorPOInvoicesFields.InvoiceApprovedStatus:
                        data = data.OrderBy(order => order.InvoiceApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case VendorPOInvoicesFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case VendorPOInvoicesFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case VendorPOInvoicesFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case VendorPOInvoicesFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    case VendorPOInvoicesFields.InvoiceAmount:
                        data = data.OrderByDescending(order => order.InvoiceAmount);
                        break;
                    case VendorPOInvoicesFields.PaymentMethod:
                        data = data.OrderByDescending(order => order.PaymentMethod);
                        break;
                    case VendorPOInvoicesFields.ReceiptDate:
                        data = data.OrderByDescending(order => order.ReceiptDate);
                        break;
                    case VendorPOInvoicesFields.ClearDate:
                        data = data.OrderByDescending(order => order.ClearDate);
                        break;
                    case VendorPOInvoicesFields.InvoiceApprovedStatus:
                        data = data.OrderByDescending(order => order.InvoiceApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static VendorPOInvoicesFields GetFieldEnum(string FieldValue)
        {
            return (VendorPOInvoicesFields)Enum.Parse(typeof(VendorPOInvoicesFields), FieldValue);
        }
    }
}
