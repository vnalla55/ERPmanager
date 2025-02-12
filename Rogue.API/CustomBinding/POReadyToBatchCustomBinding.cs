using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class POReadyToBatchCustomBinding
    {
        public enum POReadyToBatchFields
        {
            RequestDate,
            PurchaseOrderNo,
            BillableTypeName,
            VendorName,
            SubmittedBy,
            ApprovedBy,
            ReceivedDate,
            InvoiceDate,
            InvoiceAmount,
            POStatusText,
            InvoiceApprovedStatus,
            InvoiceCommentsCount,
            AssignedTo
        }

        public static IQueryable<POReadyToBatchListViewModel> ApplyFiltering(this IQueryable<POReadyToBatchListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<POReadyToBatchListViewModel> ApplyFilter(IQueryable<POReadyToBatchListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            POReadyToBatchFields FilterEnum = (POReadyToBatchFields)Enum.Parse(typeof(POReadyToBatchFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case POReadyToBatchFields.PurchaseOrderNo:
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

                case POReadyToBatchFields.AssignedTo:
                    string assignedTo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POReadyToBatchListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POReadyToBatchListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && !o.AssignedTo.Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POReadyToBatchListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo, assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POReadyToBatchListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo, assignedTo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POReadyToBatchListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.StartsWith(assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POReadyToBatchListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.EndsWith(assignedTo) == true);
                            break;
                    }
                    break;

                case POReadyToBatchFields.BillableTypeName:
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
                case POReadyToBatchFields.VendorName:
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
                case POReadyToBatchFields.SubmittedBy:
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
                            source = source.Where(o => (!string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.EndsWith(submittedBy) == true));
                            break;
                    }
                    break;
                case POReadyToBatchFields.ApprovedBy:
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
                case POReadyToBatchFields.POStatusText:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int poStatus = -1;
                    poStatus = status;
                    if (poStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.POStatus == status);
                                break;
                        }
                    break;
                case POReadyToBatchFields.RequestDate:
                    DateTime requestDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.RequestDate.Date, requestDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.RequestDate.Date, requestDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RequestDate.Date > requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RequestDate.Date >= requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RequestDate.Date < requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RequestDate.Date <= requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.RequestDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.RequestDate != null);
                            break;
                    }
                    break;
                case POReadyToBatchFields.ReceivedDate:
                    DateTime receivedDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ReceivedDate.Date, receivedDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ReceivedDate.Date, receivedDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ReceivedDate.Date > receivedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ReceivedDate.Date >= receivedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ReceivedDate.Date < receivedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ReceivedDate.Date <= receivedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ReceivedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ReceivedDate != null);
                            break;
                    }
                    break;
                case POReadyToBatchFields.InvoiceDate:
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
                case POReadyToBatchFields.InvoiceAmount:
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
                case POReadyToBatchFields.InvoiceCommentsCount:
                    int invoiceCommentsCount = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount == invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceCommentsCount > invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount >= invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceCommentsCount < invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount <= invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount != invoiceCommentsCount);
                            break;
                    }
                    break;
                case POReadyToBatchFields.InvoiceApprovedStatus:
                    int invoiceApprovedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int oldStatus = -1;
                    oldStatus = invoiceApprovedStatus;
                    if (oldStatus != -1)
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

        public static IQueryable<POReadyToBatchListViewModel> ApplyPaging(this IQueryable<POReadyToBatchListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<POReadyToBatchListViewModel> ApplySorting(this IQueryable<POReadyToBatchListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<POReadyToBatchListViewModel> AddSortExpression(IQueryable<POReadyToBatchListViewModel> data, int sortDirection, string memberName)
        {
            POReadyToBatchFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case POReadyToBatchFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case POReadyToBatchFields.BillableTypeName:
                        data = data.OrderBy(order => order.BillableTypeName);
                        break;
                    case POReadyToBatchFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case POReadyToBatchFields.SubmittedBy:
                        data = data.OrderBy(order => order.SubmittedBy);
                        break;
                    case POReadyToBatchFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case POReadyToBatchFields.AssignedTo:
                        data = data.ToList().AsQueryable<POReadyToBatchListViewModel>().OrderBy(order => order.AssignedTo);
                        break;
                    case POReadyToBatchFields.POStatusText:
                        data = data.OrderBy(order => order.POStatusText);
                        break;
                    case POReadyToBatchFields.InvoiceAmount:
                        data = data.OrderBy(order => order.InvoiceAmount);
                        break;
                    case POReadyToBatchFields.ReceivedDate:
                        data = data.OrderBy(order => order.ReceivedDate);
                        break;
                    case POReadyToBatchFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case POReadyToBatchFields.RequestDate:
                        data = data.OrderBy(order => order.RequestDate);
                        break;
                    case POReadyToBatchFields.InvoiceApprovedStatus:
                        data = data.OrderBy(order => order.InvoiceApprovedStatus);
                        break;
                    case POReadyToBatchFields.InvoiceCommentsCount:
                        data = data.OrderBy(order => order.InvoiceCommentsCount);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case POReadyToBatchFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case POReadyToBatchFields.BillableTypeName:
                        data = data.OrderByDescending(order => order.BillableTypeName);
                        break;
                    case POReadyToBatchFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case POReadyToBatchFields.SubmittedBy:
                        data = data.OrderByDescending(order => order.SubmittedBy);
                        break;
                    case POReadyToBatchFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case POReadyToBatchFields.AssignedTo:
                        data = data.ToList().AsQueryable<POReadyToBatchListViewModel>().OrderByDescending(order => order.AssignedTo);
                        break;
                    case POReadyToBatchFields.POStatusText:
                        data = data.OrderByDescending(order => order.POStatusText);
                        break;
                    case POReadyToBatchFields.InvoiceAmount:
                        data = data.OrderByDescending(order => order.InvoiceAmount);
                        break;
                    case POReadyToBatchFields.ReceivedDate:
                        data = data.OrderByDescending(order => order.ReceivedDate);
                        break;
                    case POReadyToBatchFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case POReadyToBatchFields.RequestDate:
                        data = data.OrderByDescending(order => order.RequestDate);
                        break;
                    case POReadyToBatchFields.InvoiceApprovedStatus:
                        data = data.OrderByDescending(order => order.InvoiceApprovedStatus);
                        break;
                    case POReadyToBatchFields.InvoiceCommentsCount:
                        data = data.OrderByDescending(order => order.InvoiceCommentsCount);
                        break;
                }
            }
            return data;
        }

        private static POReadyToBatchFields GetFieldEnum(string FieldValue)
        {
            return (POReadyToBatchFields)Enum.Parse(typeof(POReadyToBatchFields), FieldValue);
        }
    }
}
