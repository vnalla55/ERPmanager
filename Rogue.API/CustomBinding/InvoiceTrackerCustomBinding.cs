using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class InvoiceTrackerCustomBinding
    {
        public enum InvoiceTrackerListFields
        {
            InvoiceNo,
            TotalAmount,
            PaidStatus,
            CustomerName,
            CustomerForemanNames,
            ServiceDate,
            InvoiceDate,
            OpenTicketDate,//?
            OpenInvoiceDate,//?
            DueDate,//?
            PaymentDate//?
        }

        public static IQueryable<InvoiceTrackerListViewModel> ApplyFiltering(this IQueryable<InvoiceTrackerListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<InvoiceTrackerListViewModel> ApplyFilter(IQueryable<InvoiceTrackerListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            InvoiceTrackerListFields FilterEnum = (InvoiceTrackerListFields)Enum.Parse(typeof(InvoiceTrackerListFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                //case InvoiceTrackerListFields.InvoiceNo:
                //    string invoiceNo = Convert.ToString(filterDescriptor.Value);
                //    switch (filterDescriptor.OperatorType)
                //    {
                //        case (int)FilterOperatorType.Contains:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.Contains(invoiceNo));
                //            break;
                //        case (int)FilterOperatorType.DoesNotContain:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && !o.InvoiceNo.Contains(invoiceNo));
                //            break;
                //        case (int)FilterOperatorType.IsEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, invoiceNo) == true);
                //            break;
                //        case (int)FilterOperatorType.IsNotEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, invoiceNo) == false);
                //            break;
                //        case (int)FilterOperatorType.StartsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.StartsWith(invoiceNo) == true);
                //            break;
                //        case (int)FilterOperatorType.EndsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.EndsWith(invoiceNo) == true);
                //            break;
                //    }
                //    break;
                case InvoiceTrackerListFields.InvoiceNo:
                    decimal InvoiceNo = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceNo == InvoiceNo);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceNo > InvoiceNo);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceNo >= InvoiceNo);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceNo < InvoiceNo);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceNo <= InvoiceNo);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceNo != InvoiceNo);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.TotalAmount:
                    decimal totalAmount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalAmount == totalAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalAmount > totalAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalAmount >= totalAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalAmount < totalAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalAmount <= totalAmount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalAmount != totalAmount);
                            break;
                    }
                    break;

                case InvoiceTrackerListFields.PaidStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int paidStatus = -1;
                    paidStatus = status;
                    if (paidStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.PaidStatus == status);
                                break;
                        }
                    break;
                case InvoiceTrackerListFields.CustomerForemanNames:
                    string customerForemanNames = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerForemanNames) && o.CustomerForemanNames.Contains(customerForemanNames));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerForemanNames) && !o.CustomerForemanNames.Contains(customerForemanNames));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerForemanNames) && Equals(o.CustomerForemanNames, customerForemanNames) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerForemanNames) && Equals(o.CustomerForemanNames, customerForemanNames) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerForemanNames) && o.CustomerForemanNames.StartsWith(customerForemanNames) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerForemanNames) && o.CustomerForemanNames.EndsWith(customerForemanNames) == true);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.ServiceDate:
                    DateTime serviceDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ServiceDate.Date, serviceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ServiceDate.Date, serviceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ServiceDate.Date > serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.Date >= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ServiceDate.Date < serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.Date <= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ServiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ServiceDate != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.InvoiceDate:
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
                case InvoiceTrackerListFields.OpenTicketDate:
                    DateTime openTicketDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.OpenTicketDate.HasValue && Equals(o.OpenTicketDate.Value.Date, openTicketDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.OpenTicketDate.HasValue && Equals(o.OpenTicketDate.Value.Date, openTicketDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OpenTicketDate.HasValue && o.OpenTicketDate.Value.Date > openTicketDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OpenTicketDate.HasValue && o.OpenTicketDate.Value.Date >= openTicketDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OpenTicketDate.HasValue && o.OpenTicketDate.Value.Date < openTicketDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OpenTicketDate.HasValue && o.OpenTicketDate.Value.Date <= openTicketDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.OpenTicketDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.OpenTicketDate != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.OpenInvoiceDate:
                    DateTime openInvoiceDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.OpenInvoiceDate.HasValue && Equals(o.OpenInvoiceDate.Value.Date, openInvoiceDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.OpenInvoiceDate.HasValue && Equals(o.OpenInvoiceDate.Value.Date, openInvoiceDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OpenInvoiceDate.HasValue && o.OpenInvoiceDate.Value.Date > openInvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OpenInvoiceDate.HasValue && o.OpenInvoiceDate.Value.Date >= openInvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OpenInvoiceDate.HasValue && o.OpenInvoiceDate.Value.Date < openInvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OpenInvoiceDate.HasValue && o.OpenInvoiceDate.Value.Date <= openInvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.OpenInvoiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.OpenInvoiceDate != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.DueDate:
                    DateTime dueDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, dueDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, dueDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date > dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date >= dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date < dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date <= dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.DueDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate != null);
                            break;
                    }
                    break;
                case InvoiceTrackerListFields.PaymentDate:
                    DateTime paymentDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.PaymentDate.HasValue && Equals(o.PaymentDate.Value.Date, paymentDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.PaymentDate.HasValue && Equals(o.PaymentDate.Value.Date, paymentDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.PaymentDate.HasValue && o.PaymentDate.Value.Date > paymentDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.PaymentDate.HasValue && o.PaymentDate.Value.Date >= paymentDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.PaymentDate.HasValue && o.PaymentDate.Value.Date < paymentDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.PaymentDate.HasValue && o.PaymentDate.Value.Date <= paymentDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.PaymentDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.PaymentDate != null);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<InvoiceTrackerListViewModel> ApplyPaging(this IQueryable<InvoiceTrackerListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<InvoiceTrackerListViewModel> ApplySorting(this IQueryable<InvoiceTrackerListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<InvoiceTrackerListViewModel> AddSortExpression(IQueryable<InvoiceTrackerListViewModel> data, int sortDirection, string memberName)
        {
            InvoiceTrackerListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case InvoiceTrackerListFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case InvoiceTrackerListFields.TotalAmount:
                        data = data.OrderBy(order => order.TotalAmount);
                        break;
                    case InvoiceTrackerListFields.PaidStatus:
                        data = data.OrderBy(order => order.PaidStatus);
                        break;
                    case InvoiceTrackerListFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case InvoiceTrackerListFields.CustomerForemanNames:
                        data = data.OrderBy(order => order.CustomerForemanNames);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case InvoiceTrackerListFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case InvoiceTrackerListFields.TotalAmount:
                        data = data.OrderByDescending(order => order.TotalAmount);
                        break;
                    case InvoiceTrackerListFields.PaidStatus:
                        data = data.OrderByDescending(order => order.PaidStatus);
                        break;
                    case InvoiceTrackerListFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case InvoiceTrackerListFields.CustomerForemanNames:
                        data = data.OrderByDescending(order => order.CustomerForemanNames);
                        break;
                }
            }
            return data;
        }

        private static InvoiceTrackerListFields GetFieldEnum(string FieldValue)
        {
            return (InvoiceTrackerListFields)Enum.Parse(typeof(InvoiceTrackerListFields), FieldValue);
        }
    }
}
