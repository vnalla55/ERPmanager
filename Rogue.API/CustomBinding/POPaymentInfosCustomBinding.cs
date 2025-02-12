using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class POPaymentInfosCustomBinding
    {
        public enum PurchaseOrderPaymentInfoFields
        {
            PurchaseOrderNo,
            PORecurringTypeName,
            PaymentTermNote,
            PaymentMethodName,
            PaidStatus,
            POStatus,
            ApprovedStatus,
            ApprovedBy,
            RejectReason
        }

        public static IQueryable<PurchaseOrderPaymentInfo> ApplyFiltering(this IQueryable<PurchaseOrderPaymentInfo> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<PurchaseOrderPaymentInfo> ApplyFilter(IQueryable<PurchaseOrderPaymentInfo> source, FilterDescriptorModel filterDescriptor)
        {
            PurchaseOrderPaymentInfoFields FilterEnum = (PurchaseOrderPaymentInfoFields)Enum.Parse(typeof(PurchaseOrderPaymentInfoFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case PurchaseOrderPaymentInfoFields.PurchaseOrderNo:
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
                case PurchaseOrderPaymentInfoFields.PORecurringTypeName:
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
                case PurchaseOrderPaymentInfoFields.PaymentTermNote:
                    string paymentTermNote = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && o.PaymentTermNote.Contains(paymentTermNote));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && !o.PaymentTermNote.Contains(paymentTermNote));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && Equals(o.PaymentTermNote, paymentTermNote) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && Equals(o.PaymentTermNote, paymentTermNote) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && o.PaymentTermNote.StartsWith(paymentTermNote) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentTermNote) && o.PaymentTermNote.EndsWith(paymentTermNote) == true);
                            break;
                    }
                    break;
                case PurchaseOrderPaymentInfoFields.PaymentMethodName:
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
                case PurchaseOrderPaymentInfoFields.ApprovedBy:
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
                case PurchaseOrderPaymentInfoFields.POStatus:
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
                case PurchaseOrderPaymentInfoFields.PaidStatus:
                    int paidStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int paisStatus = -1;
                    paisStatus = paidStatus;
                    if (paisStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.PaidStatus == paidStatus);
                                break;
                        }
                    break;
                case PurchaseOrderPaymentInfoFields.ApprovedStatus:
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
            }
            return source;
        }

        public static IQueryable<PurchaseOrderPaymentInfo> ApplyPaging(this IQueryable<PurchaseOrderPaymentInfo> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<PurchaseOrderPaymentInfo> ApplySorting(this IQueryable<PurchaseOrderPaymentInfo> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<PurchaseOrderPaymentInfo> AddSortExpression(IQueryable<PurchaseOrderPaymentInfo> data, int sortDirection, string memberName)
        {
            PurchaseOrderPaymentInfoFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PurchaseOrderPaymentInfoFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case PurchaseOrderPaymentInfoFields.PORecurringTypeName:
                        data = data.OrderBy(order => order.PORecurringTypeName);
                        break;
                    case PurchaseOrderPaymentInfoFields.PaymentMethodName:
                        data = data.OrderBy(order => order.PaymentMethodName);
                        break;
                    case PurchaseOrderPaymentInfoFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case PurchaseOrderPaymentInfoFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case PurchaseOrderPaymentInfoFields.PaidStatus:
                        data = data.OrderBy(order => order.PaidStatus);
                        break;
                    case PurchaseOrderPaymentInfoFields.POStatus:
                        data = data.OrderBy(order => order.POStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PurchaseOrderPaymentInfoFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case PurchaseOrderPaymentInfoFields.PORecurringTypeName:
                        data = data.OrderByDescending(order => order.PORecurringTypeName);
                        break;
                    case PurchaseOrderPaymentInfoFields.PaymentMethodName:
                        data = data.OrderByDescending(order => order.PaymentMethodName);
                        break;
                    case PurchaseOrderPaymentInfoFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case PurchaseOrderPaymentInfoFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case PurchaseOrderPaymentInfoFields.PaidStatus:
                        data = data.OrderByDescending(order => order.PaidStatus);
                        break;
                    case PurchaseOrderPaymentInfoFields.POStatus:
                        data = data.OrderByDescending(order => order.POStatus);
                        break;
                }
            }
            return data;
        }

        private static PurchaseOrderPaymentInfoFields GetFieldEnum(string FieldValue)
        {
            return (PurchaseOrderPaymentInfoFields)Enum.Parse(typeof(PurchaseOrderPaymentInfoFields), FieldValue);
        }
    }
}
