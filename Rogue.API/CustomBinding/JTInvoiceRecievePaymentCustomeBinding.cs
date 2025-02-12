using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using static Rogue.API.CustomBinding.AssetExpenseCustomeBinding;

namespace Rogue.API.CustomBinding
{
    public static class JTInvoiceRecievePaymentCustomeBinding
    {
        public enum JTInvoiceRecievePaymentFields
        {
            InvoiceNo,
            GrandTotal,
            OpenAmount,
            AmountPaid
        }

        public static IQueryable<ReceivePaymentDetailViewModel> ApplyFiltering(this IQueryable<ReceivePaymentDetailViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ReceivePaymentDetailViewModel> ApplyFilter(IQueryable<ReceivePaymentDetailViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            JTInvoiceRecievePaymentFields FilterEnum = (JTInvoiceRecievePaymentFields)Enum.Parse(typeof(JTInvoiceRecievePaymentFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case JTInvoiceRecievePaymentFields.InvoiceNo:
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
                case JTInvoiceRecievePaymentFields.GrandTotal:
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
                case JTInvoiceRecievePaymentFields.OpenAmount:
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
                case JTInvoiceRecievePaymentFields.AmountPaid:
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

        public static IQueryable<ReceivePaymentDetailViewModel> ApplyPaging(this IQueryable<ReceivePaymentDetailViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ReceivePaymentDetailViewModel> ApplySorting(this IQueryable<ReceivePaymentDetailViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ReceivePaymentDetailViewModel> AddSortExpression(IQueryable<ReceivePaymentDetailViewModel> data, int sortDirection, string memberName)
        {
            JTInvoiceRecievePaymentFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case JTInvoiceRecievePaymentFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case JTInvoiceRecievePaymentFields.GrandTotal:
                        data = data.OrderBy(order => order.GrandTotal);
                        break;
                    case JTInvoiceRecievePaymentFields.OpenAmount:
                        data = data.OrderBy(order => order.OpenAmount);
                        break;
                    case JTInvoiceRecievePaymentFields.AmountPaid:
                        data = data.OrderBy(order => order.AmountPaid);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case JTInvoiceRecievePaymentFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case JTInvoiceRecievePaymentFields.GrandTotal:
                        data = data.OrderByDescending(order => order.GrandTotal);
                        break;
                    case JTInvoiceRecievePaymentFields.OpenAmount:
                        data = data.OrderByDescending(order => order.OpenAmount);
                        break;
                    case JTInvoiceRecievePaymentFields.AmountPaid:
                        data = data.OrderByDescending(order => order.AmountPaid);
                        break;
                }
            }
            return data;
        }

        private static JTInvoiceRecievePaymentFields GetFieldEnum(string FieldValue)
        {
            return (JTInvoiceRecievePaymentFields)Enum.Parse(typeof(JTInvoiceRecievePaymentFields), FieldValue);
        }
    }
}
