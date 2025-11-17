using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class VendorsPurchaseOrdersCustomBinding
    {
        public enum VendorsPurchaseOrdersFields
        {
            PurchaseOrderNo,
            PORecurringTypeName,
            CreadtedByName,
            PaymentMethodName,
            LeaseLocationName,
            BranchLocationName,
            GrandTotal,
            InvoiceNo,
            InvoiceAmount,
            //PaidStatus,
            POStatus,
            ApprovedStatus,
            ApprovedBy,
            RejectReason,
            InvoiceCommentsCount,
            InvoiceApprovedStatus,
            InvoiceApprovedBy,
            InvoiceRejectReason,
            ServiceDate
        }

        public static IQueryable<VendorPurchaseOrders> ApplyFiltering(this IQueryable<VendorPurchaseOrders> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<VendorPurchaseOrders> ApplyFilter(IQueryable<VendorPurchaseOrders> source, FilterDescriptorModel filterDescriptor)
        {
            VendorsPurchaseOrdersFields FilterEnum = (VendorsPurchaseOrdersFields)Enum.Parse(typeof(VendorsPurchaseOrdersFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case VendorsPurchaseOrdersFields.PurchaseOrderNo:
                    string assetName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.Contains(assetName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && !o.PurchaseOrderNo.Contains(assetName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, assetName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, assetName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.StartsWith(assetName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.EndsWith(assetName) == true);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.PORecurringTypeName:
                    string poRecurringTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.Contains(poRecurringTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && !o.PORecurringTypeName.Contains(poRecurringTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && Equals(o.PORecurringTypeName, poRecurringTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && Equals(o.PORecurringTypeName, poRecurringTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.StartsWith(poRecurringTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.EndsWith(poRecurringTypeName) == true);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.CreadtedByName:
                    string creadtedByName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreadtedByName) && o.CreadtedByName.Contains(creadtedByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreadtedByName) && !o.CreadtedByName.Contains(creadtedByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreadtedByName) && Equals(o.CreadtedByName, creadtedByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreadtedByName) && Equals(o.CreadtedByName, creadtedByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreadtedByName) && o.CreadtedByName.StartsWith(creadtedByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreadtedByName) && o.CreadtedByName.EndsWith(creadtedByName) == true);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.PaymentMethodName:
                    string paymentMethodName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethodName) && o.PaymentMethodName.Contains(paymentMethodName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethodName) && !o.PaymentMethodName.Contains(paymentMethodName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethodName) && Equals(o.PaymentMethodName, paymentMethodName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethodName) && Equals(o.PaymentMethodName, paymentMethodName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethodName) && o.PaymentMethodName.StartsWith(paymentMethodName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentMethodName) && o.PaymentMethodName.EndsWith(paymentMethodName) == true);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.LeaseLocationName:
                    string leaseLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && !o.LeaseLocationName.Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.StartsWith(leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.EndsWith(leaseLocationName) == true);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.BranchLocationName:
                    string branchLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.Contains(branchLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.Contains(branchLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.StartsWith(branchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.EndsWith(branchLocationName) == true);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.InvoiceNo:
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
                case VendorsPurchaseOrdersFields.ApprovedBy:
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
                case VendorsPurchaseOrdersFields.RejectReason:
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
                case VendorsPurchaseOrdersFields.InvoiceApprovedBy:
                    string invoiceApprovedBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceApprovedBy) && o.InvoiceApprovedBy.Contains(invoiceApprovedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceApprovedBy) && !o.InvoiceApprovedBy.Contains(invoiceApprovedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceApprovedBy) && Equals(o.InvoiceApprovedBy, invoiceApprovedBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceApprovedBy) && Equals(o.InvoiceApprovedBy, invoiceApprovedBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceApprovedBy) && o.InvoiceApprovedBy.StartsWith(invoiceApprovedBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceApprovedBy) && o.InvoiceApprovedBy.EndsWith(invoiceApprovedBy) == true);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.InvoiceRejectReason:
                    string invoiceRejectReason = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceRejectReason) && o.InvoiceRejectReason.Contains(invoiceRejectReason));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceRejectReason) && !o.InvoiceRejectReason.Contains(invoiceRejectReason));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceRejectReason) && Equals(o.InvoiceRejectReason, invoiceRejectReason) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceRejectReason) && Equals(o.InvoiceRejectReason, invoiceRejectReason) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceRejectReason) && o.InvoiceRejectReason.StartsWith(invoiceRejectReason) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceRejectReason) && o.InvoiceRejectReason.EndsWith(invoiceRejectReason) == true);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.POStatus:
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
                case VendorsPurchaseOrdersFields.ApprovedStatus:
                    int approvedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int poListStatus = -1;
                    poListStatus = approvedStatus;
                    if (poListStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedStatus);
                                break;
                        }
                    break;
                case VendorsPurchaseOrdersFields.InvoiceApprovedStatus:
                    int invapprovedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int invoiceListStatus = -1;
                    poListStatus = invapprovedStatus;
                    if (invoiceListStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.InvoiceApprovedStatus == invapprovedStatus);
                                break;
                        }
                    break;
                case VendorsPurchaseOrdersFields.GrandTotal:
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
                case VendorsPurchaseOrdersFields.InvoiceAmount:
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
                case VendorsPurchaseOrdersFields.InvoiceCommentsCount:
                    int commentCount = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount == commentCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceCommentsCount > commentCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount >= commentCount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceCommentsCount < commentCount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount <= commentCount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount != commentCount);
                            break;
                    }
                    break;
                case VendorsPurchaseOrdersFields.ServiceDate:
                    DateTime serviceDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.ServiceDate.HasValue && Equals(o.ServiceDate.Value.Date, serviceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.ServiceDate.HasValue && Equals(o.ServiceDate.Value.Date, serviceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ServiceDate.HasValue && o.ServiceDate.Value.Date > serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.HasValue && o.ServiceDate.Value.Date >= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ServiceDate.HasValue && o.ServiceDate.Value.Date < serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.HasValue && o.ServiceDate.Value.Date <= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.ServiceDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ServiceDate.HasValue);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<VendorPurchaseOrders> ApplyPaging(this IQueryable<VendorPurchaseOrders> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<VendorPurchaseOrders> ApplySorting(this IQueryable<VendorPurchaseOrders> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<VendorPurchaseOrders> AddSortExpression(IQueryable<VendorPurchaseOrders> data, int sortDirection, string memberName)
        {
            VendorsPurchaseOrdersFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case VendorsPurchaseOrdersFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case VendorsPurchaseOrdersFields.PORecurringTypeName:
                        data = data.OrderBy(order => order.PORecurringTypeName);
                        break;
                    case VendorsPurchaseOrdersFields.PaymentMethodName:
                        data = data.OrderBy(order => order.PaymentMethodName);
                        break;
                    case VendorsPurchaseOrdersFields.CreadtedByName:
                        data = data.OrderBy(order => order.CreadtedByName);
                        break;
                    case VendorsPurchaseOrdersFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case VendorsPurchaseOrdersFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case VendorsPurchaseOrdersFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case VendorsPurchaseOrdersFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case VendorsPurchaseOrdersFields.POStatus:
                        data = data.OrderBy(order => order.POStatus);
                        break;
                    case VendorsPurchaseOrdersFields.GrandTotal:
                        data = data.OrderBy(order => order.GrandTotal);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceAmount:
                        data = data.OrderBy(order => order.InvoiceAmount);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceCommentsCount:
                        data = data.OrderBy(order => order.InvoiceCommentsCount);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceApprovedBy:
                        data = data.OrderBy(order => order.InvoiceApprovedBy);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceApprovedStatus:
                        data = data.OrderBy(order => order.InvoiceApprovedStatus);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceRejectReason:
                        data = data.OrderBy(order => order.InvoiceRejectReason);
                        break;
                    case VendorsPurchaseOrdersFields.RejectReason:
                        data = data.OrderBy(order => order.RejectReason);
                        break;
                    case VendorsPurchaseOrdersFields.ServiceDate:
                        data = data.OrderBy(order => order.ServiceDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case VendorsPurchaseOrdersFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case VendorsPurchaseOrdersFields.PORecurringTypeName:
                        data = data.OrderByDescending(order => order.PORecurringTypeName);
                        break;
                    case VendorsPurchaseOrdersFields.PaymentMethodName:
                        data = data.OrderByDescending(order => order.PaymentMethodName);
                        break;
                    case VendorsPurchaseOrdersFields.CreadtedByName:
                        data = data.OrderByDescending(order => order.CreadtedByName);
                        break;
                    case VendorsPurchaseOrdersFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case VendorsPurchaseOrdersFields.BranchLocationName:
                        data = data.OrderByDescending(order => order.BranchLocationName);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case VendorsPurchaseOrdersFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case VendorsPurchaseOrdersFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case VendorsPurchaseOrdersFields.POStatus:
                        data = data.OrderByDescending(order => order.POStatus);
                        break;
                    case VendorsPurchaseOrdersFields.GrandTotal:
                        data = data.OrderByDescending(order => order.GrandTotal);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceAmount:
                        data = data.OrderByDescending(order => order.InvoiceAmount);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceCommentsCount:
                        data = data.OrderByDescending(order => order.InvoiceCommentsCount);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceApprovedBy:
                        data = data.OrderByDescending(order => order.InvoiceApprovedBy);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceApprovedStatus:
                        data = data.OrderByDescending(order => order.InvoiceApprovedStatus);
                        break;
                    case VendorsPurchaseOrdersFields.InvoiceRejectReason:
                        data = data.OrderByDescending(order => order.InvoiceRejectReason);
                        break;
                    case VendorsPurchaseOrdersFields.RejectReason:
                        data = data.OrderByDescending(order => order.RejectReason);
                        break;
                    case VendorsPurchaseOrdersFields.ServiceDate:
                        data = data.OrderByDescending(order => order.ServiceDate);
                        break;
                }
            }
            return data;
        }

        private static VendorsPurchaseOrdersFields GetFieldEnum(string FieldValue)
        {
            return (VendorsPurchaseOrdersFields)Enum.Parse(typeof(VendorsPurchaseOrdersFields), FieldValue);
        }
    }
}
