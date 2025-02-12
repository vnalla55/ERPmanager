using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using static Rogue.API.CustomBinding.AssetExpenseCustomeBinding;

namespace Rogue.API.CustomBinding
{
    public static class VendorPaymentPaymentCustomeBinding
    {
        public enum VendorPaymentPaymentPaymentFields
        {
            InvoiceNo,
            GrandTotal,
            OpenAmount,
            AmountPaid
        }

        public static IQueryable<VendorPaymentViewModel> ApplyFiltering(this IQueryable<VendorPaymentViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<VendorPaymentViewModel> ApplyFilter(IQueryable<VendorPaymentViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            VendorPaymentPaymentPaymentFields FilterEnum = (VendorPaymentPaymentPaymentFields)Enum.Parse(typeof(VendorPaymentPaymentPaymentFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case VendorPaymentPaymentPaymentFields.InvoiceNo:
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
                case VendorPaymentPaymentPaymentFields.GrandTotal:
                    decimal grandTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.GrandTotal == grandTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.GrandTotal > grandTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.GrandTotal >= grandTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.GrandTotal < grandTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.GrandTotal <= grandTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.GrandTotal != grandTotal);
                            break;
                    }
                    break;
                case VendorPaymentPaymentPaymentFields.OpenAmount:
                    decimal openAmount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OpenAmount == openAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OpenAmount > openAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OpenAmount >= openAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OpenAmount < openAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OpenAmount <= openAmount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OpenAmount != openAmount);
                            break;
                    }
                    break;
                case VendorPaymentPaymentPaymentFields.AmountPaid:
                    decimal amountPaid = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.AmountPaid == amountPaid);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.AmountPaid > amountPaid);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.AmountPaid >= amountPaid);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.AmountPaid < amountPaid);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.AmountPaid <= amountPaid);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.AmountPaid != amountPaid);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<VendorPaymentViewModel> ApplyPaging(this IQueryable<VendorPaymentViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<VendorPaymentViewModel> ApplySorting(this IQueryable<VendorPaymentViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<VendorPaymentViewModel> AddSortExpression(IQueryable<VendorPaymentViewModel> data, int sortDirection, string memberName)
        {
            VendorPaymentPaymentPaymentFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case VendorPaymentPaymentPaymentFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case VendorPaymentPaymentPaymentFields.GrandTotal:
                        data = data.OrderBy(order => order.GrandTotal);
                        break;
                    case VendorPaymentPaymentPaymentFields.OpenAmount:
                        data = data.OrderBy(order => order.OpenAmount);
                        break;
                    case VendorPaymentPaymentPaymentFields.AmountPaid:
                        data = data.OrderBy(order => order.AmountPaid);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case VendorPaymentPaymentPaymentFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case VendorPaymentPaymentPaymentFields.GrandTotal:
                        data = data.OrderByDescending(order => order.GrandTotal);
                        break;
                    case VendorPaymentPaymentPaymentFields.OpenAmount:
                        data = data.OrderByDescending(order => order.OpenAmount);
                        break;
                    case VendorPaymentPaymentPaymentFields.AmountPaid:
                        data = data.OrderByDescending(order => order.AmountPaid);
                        break;
                }
            }
            return data;
        }

        private static VendorPaymentPaymentPaymentFields GetFieldEnum(string FieldValue)
        {
            return (VendorPaymentPaymentPaymentFields)Enum.Parse(typeof(VendorPaymentPaymentPaymentFields), FieldValue);
        }
    }
}
