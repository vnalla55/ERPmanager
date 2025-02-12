using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ProcessBillCustomBinding
    {
        public enum ProcessBillFields
        {
            BillNo,
            VendorName,
            InvoiceNo,
            InvoiceDate,
            DueDate,
            PoNo,
            Total
        }

        public static IQueryable<ProcessBillViewModel> ApplyFiltering(this IQueryable<ProcessBillViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ProcessBillViewModel> ApplyFilter(IQueryable<ProcessBillViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ProcessBillFields FilterEnum = (ProcessBillFields)Enum.Parse(typeof(ProcessBillFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ProcessBillFields.BillNo:
                    decimal billNo = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.BillNo == billNo);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.BillNo > billNo);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.BillNo >= billNo);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.BillNo < billNo);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.BillNo <= billNo);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.BillNo != billNo);
                            break;
                    }
                    break;
                case ProcessBillFields.VendorName:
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
                case ProcessBillFields.InvoiceNo:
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
                case ProcessBillFields.InvoiceDate:
                    DateTime invoiceDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceDate.HasValue && Equals(o.InvoiceDate.Value.Date, invoiceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceDate.HasValue && Equals(o.InvoiceDate.Value.Date, invoiceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date > invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date >= invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date < invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date <= invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.InvoiceDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.InvoiceDate.HasValue);
                            break;
                    }
                    break;
                case ProcessBillFields.DueDate:
                    DateTime dueDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && Equals(o.DueDate.Value.Date, dueDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && Equals(o.DueDate.Value.Date, dueDate.Date) == false);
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
                            source = source.Where(o => !o.DueDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate.HasValue);
                            break;
                    }
                    break;
                case ProcessBillFields.PoNo:
                    string poNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNo) && o.PoNo.Contains(poNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNo) && !o.PoNo.Contains(poNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNo) && Equals(o.PoNo, poNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNo) && Equals(o.PoNo, poNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNo) && o.PoNo.StartsWith(poNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PoNo) && o.PoNo.EndsWith(poNo) == true);
                            break;
                    }
                    break;
                case ProcessBillFields.Total:
                    decimal total = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Total == total);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Total > total);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Total >= total);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Total < total);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Total <= total);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Total != total);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<ProcessBillViewModel> ApplyPaging(this IQueryable<ProcessBillViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ProcessBillViewModel> ApplySorting(this IQueryable<ProcessBillViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ProcessBillViewModel> AddSortExpression(IQueryable<ProcessBillViewModel> data, int sortDirection, string memberName)
        {
            ProcessBillFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ProcessBillFields.BillNo:
                        data = data.OrderBy(order => order.BillNo);
                        break;
                    case ProcessBillFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case ProcessBillFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case ProcessBillFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case ProcessBillFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    case ProcessBillFields.PoNo:
                        data = data.OrderBy(order => order.PoNo);
                        break;
                    case ProcessBillFields.Total:
                        data = data.OrderBy(order => order.Total);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ProcessBillFields.BillNo:
                        data = data.OrderByDescending(order => order.BillNo);
                        break;
                    case ProcessBillFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case ProcessBillFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case ProcessBillFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case ProcessBillFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    case ProcessBillFields.PoNo:
                        data = data.OrderByDescending(order => order.PoNo);
                        break;
                    case ProcessBillFields.Total:
                        data = data.OrderByDescending(order => order.Total);
                        break;
                }
            }
            return data;
        }

        private static ProcessBillFields GetFieldEnum(string FieldValue)
        {
            return (ProcessBillFields)Enum.Parse(typeof(ProcessBillFields), FieldValue);
        }
    }
}
