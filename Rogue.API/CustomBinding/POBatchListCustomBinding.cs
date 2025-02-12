using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class POBatchListCustomBinding
    {
        public enum POBatchFields
        {
            BatchNo,
            SubmittedDate,
            SubmittedBy,
            InvoiceQty,
            TotalBatchCost,
            BillableTypeName,
            BillOutTotal,
            Markup,
            BatchStatus,
            BatchStatusText
        }

        public static IQueryable<POBatchListViewModel> ApplyFiltering(this IQueryable<POBatchListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<POBatchListViewModel> ApplyFilter(IQueryable<POBatchListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            POBatchFields FilterEnum = (POBatchFields)Enum.Parse(typeof(POBatchFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case POBatchFields.BatchNo:
                    string purchaseOrderNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && !o.BatchNo.Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && Equals(o.BatchNo, purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && Equals(o.BatchNo, purchaseOrderNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.StartsWith(purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.EndsWith(purchaseOrderNo) == true);
                            break;
                    }
                    break;
                case POBatchFields.SubmittedDate:
                    DateTime submittedDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.SubmittedDate.Date, submittedDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.SubmittedDate.Date, submittedDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.SubmittedDate.Date > submittedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.SubmittedDate.Date >= submittedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.SubmittedDate.Date < submittedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.SubmittedDate.Date <= submittedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.SubmittedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.SubmittedDate != null);
                            break;
                    }
                    break;
                case POBatchFields.SubmittedBy:
                    string submittedBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.Contains(submittedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && !o.SubmittedBy.Contains(submittedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && Equals(o.SubmittedBy, submittedBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && Equals(o.SubmittedBy, submittedBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.StartsWith(submittedBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.EndsWith(submittedBy) == true);
                            break;
                    }
                    break;
                case POBatchFields.InvoiceQty:
                    decimal invoiceQty = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceQty == invoiceQty);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceQty > invoiceQty);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceQty >= invoiceQty);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceQty < invoiceQty);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceQty <= invoiceQty);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceQty != invoiceQty);
                            break;
                    }
                    break;
                case POBatchFields.TotalBatchCost:
                    decimal totalBatchCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalBatchCost == totalBatchCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalBatchCost > totalBatchCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalBatchCost >= totalBatchCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalBatchCost < totalBatchCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalBatchCost <= totalBatchCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalBatchCost != totalBatchCost);
                            break;
                    }
                    break;
                case POBatchFields.BillableTypeName:
                    string billableName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && !o.BillableTypeName.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && Equals(o.BillableTypeName, billableName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && Equals(o.BillableTypeName, billableName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.StartsWith(billableName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.EndsWith(billableName) == true);
                            break;
                    }
                    break;
                case POBatchFields.BillOutTotal:
                    decimal billOutTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.BillOutTotal == billOutTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.BillOutTotal > billOutTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.BillOutTotal >= billOutTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.BillOutTotal < billOutTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.BillOutTotal <= billOutTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.BillOutTotal != billOutTotal);
                            break;
                    }
                    break;
                case POBatchFields.Markup:
                    decimal markUp = Convert.ToDecimal(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Markup == markUp);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Markup > markUp);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Markup >= markUp);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Markup < markUp);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Markup <= markUp);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Markup != markUp);
                            break;
                    }
                    break;
                case POBatchFields.BatchStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int afeStatus = -1;
                    afeStatus = status;
                    if (afeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.BatchStatus == status);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<POBatchListViewModel> ApplyPaging(this IQueryable<POBatchListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<POBatchListViewModel> ApplySorting(this IQueryable<POBatchListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<POBatchListViewModel> AddSortExpression(IQueryable<POBatchListViewModel> data, int sortDirection, string memberName)
        {
            POBatchFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case POBatchFields.BatchNo:
                        data = data.OrderBy(order => order.BatchNo);
                        break;
                    case POBatchFields.SubmittedDate:
                        data = data.OrderBy(order => order.SubmittedDate);
                        break;
                    case POBatchFields.SubmittedBy:
                        data = data.OrderBy(order => order.SubmittedBy);
                        break;
                    case POBatchFields.InvoiceQty:
                        data = data.OrderBy(order => order.InvoiceQty);
                        break;
                    case POBatchFields.TotalBatchCost:
                        data = data.OrderBy(order => order.TotalBatchCost);
                        break;
                    case POBatchFields.BillableTypeName:
                        data = data.OrderBy(order => order.BillableTypeName);
                        break;
                    case POBatchFields.BillOutTotal:
                        data = data.OrderBy(order => order.BillOutTotal);
                        break;
                    case POBatchFields.Markup:
                        data = data.OrderBy(order => order.Markup);
                        break;
                    case POBatchFields.BatchStatus:
                        data = data.OrderBy(order => order.BatchStatus);
                        break;
                    case POBatchFields.BatchStatusText:
                        data = data.OrderBy(order => order.BatchStatusText);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case POBatchFields.BatchNo:
                        data = data.OrderByDescending(order => order.BatchNo);
                        break;
                    case POBatchFields.SubmittedDate:
                        data = data.OrderByDescending(order => order.SubmittedDate);
                        break;
                    case POBatchFields.SubmittedBy:
                        data = data.OrderByDescending(order => order.SubmittedBy);
                        break;
                    case POBatchFields.InvoiceQty:
                        data = data.OrderByDescending(order => order.InvoiceQty);
                        break;
                    case POBatchFields.TotalBatchCost:
                        data = data.OrderByDescending(order => order.TotalBatchCost);
                        break;
                    case POBatchFields.BillableTypeName:
                        data = data.OrderByDescending(order => order.BillableTypeName);
                        break;
                    case POBatchFields.BillOutTotal:
                        data = data.OrderByDescending(order => order.BillOutTotal);
                        break;
                    case POBatchFields.Markup:
                        data = data.OrderByDescending(order => order.Markup);
                        break;
                    case POBatchFields.BatchStatus:
                        data = data.OrderByDescending(order => order.BatchStatus);
                        break;
                    case POBatchFields.BatchStatusText:
                        data = data.OrderByDescending(order => order.BatchStatusText);
                        break;
                }
            }
            return data;
        }

        private static POBatchFields GetFieldEnum(string FieldValue)
        {
            return (POBatchFields)Enum.Parse(typeof(POBatchFields), FieldValue);
        }
    }
}
