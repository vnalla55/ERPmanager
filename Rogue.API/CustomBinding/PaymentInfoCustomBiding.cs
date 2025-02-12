using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class PaymentInfoCustomBiding
    {
        public enum PaymentInfoFields
        {
            PaymentDate,
            PaymentMethod,
            Amount,
            ConfirmationNo,
            DueDate,
            ReferenceNumber,
            ApprovedStatus
        }

        public static IQueryable<POInvoicePaymentInfoViewModel> ApplyFiltering(this IQueryable<POInvoicePaymentInfoViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<POInvoicePaymentInfoViewModel> ApplyFilter(IQueryable<POInvoicePaymentInfoViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PaymentInfoFields FilterEnum = (PaymentInfoFields)Enum.Parse(typeof(PaymentInfoFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case PaymentInfoFields.PaymentDate:
                    DateTime PaymentDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.PaymentDate, PaymentDate) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.PaymentDate, PaymentDate) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.PaymentDate.Date > PaymentDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.PaymentDate.Date >= PaymentDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.PaymentDate.Date < PaymentDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.PaymentDate.Date <= PaymentDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.PaymentDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.PaymentDate != null);
                            break;
                    }
                    break;
                case PaymentInfoFields.PaymentMethod:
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
                case PaymentInfoFields.Amount:
                    decimal Amount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Amount == Amount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Amount > Amount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Amount >= Amount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Amount < Amount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Amount <= Amount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Amount != Amount);
                            break;
                    }
                    break;
                case PaymentInfoFields.DueDate:
                    DateTime DueDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, DueDate.Date) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, DueDate.Date) == false));
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date > DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date >= DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date < DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date <= DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.DueDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate.HasValue);
                            break;
                    }
                    break;
                case PaymentInfoFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int afeStatus = -1;
                    afeStatus = status;
                    if (afeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
                case PaymentInfoFields.ConfirmationNo:
                    string ConfirmationNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ConfirmationNo) && o.ConfirmationNo.Contains(ConfirmationNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ConfirmationNo) && !o.ConfirmationNo.Contains(ConfirmationNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ConfirmationNo) && Equals(o.ConfirmationNo, ConfirmationNo) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ConfirmationNo) && Equals(o.ConfirmationNo, ConfirmationNo) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ConfirmationNo) && o.ConfirmationNo.StartsWith(ConfirmationNo) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ConfirmationNo) && o.ConfirmationNo.EndsWith(ConfirmationNo) == true));
                            break;
                    }
                    break;
                case PaymentInfoFields.ReferenceNumber:
                    string ReferenceNumber = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReferenceNumber) && o.ReferenceNumber.Contains(ReferenceNumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReferenceNumber) && !o.ReferenceNumber.Contains(ReferenceNumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ReferenceNumber) && Equals(o.ReferenceNumber, ReferenceNumber) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ReferenceNumber) && Equals(o.ReferenceNumber, ReferenceNumber) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ReferenceNumber) && o.ReferenceNumber.StartsWith(ReferenceNumber) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ReferenceNumber) && o.ReferenceNumber.EndsWith(ReferenceNumber) == true));
                            break;
                    }
                    break;

            }
            return source;
        }

        public static IQueryable<POInvoicePaymentInfoViewModel> ApplyPaging(this IQueryable<POInvoicePaymentInfoViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<POInvoicePaymentInfoViewModel> ApplySorting(this IQueryable<POInvoicePaymentInfoViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<POInvoicePaymentInfoViewModel> AddSortExpression(IQueryable<POInvoicePaymentInfoViewModel> data, int sortDirection, string memberName)
        {
            PaymentInfoFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PaymentInfoFields.PaymentDate:
                        data = data.OrderBy(order => order.PaymentDate);
                        break;
                    case PaymentInfoFields.PaymentMethod:
                        data = data.OrderBy(order => order.PaymentMethod);
                        break;
                    case PaymentInfoFields.Amount:
                        data = data.OrderBy(order => order.Amount);
                        break;
                    case PaymentInfoFields.ConfirmationNo:
                        data = data.OrderBy(order => order.ConfirmationNo);
                        break;
                    case PaymentInfoFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    case PaymentInfoFields.ReferenceNumber:
                        data = data.OrderBy(order => order.ReferenceNumber);
                        break;
                    case PaymentInfoFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PaymentInfoFields.PaymentDate:
                        data = data.OrderByDescending(order => order.PaymentDate);
                        break;
                    case PaymentInfoFields.PaymentMethod:
                        data = data.OrderByDescending(order => order.PaymentMethod);
                        break;
                    case PaymentInfoFields.Amount:
                        data = data.OrderByDescending(order => order.Amount);
                        break;
                    case PaymentInfoFields.ConfirmationNo:
                        data = data.OrderByDescending(order => order.ConfirmationNo);
                        break;
                    case PaymentInfoFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    case PaymentInfoFields.ReferenceNumber:
                        data = data.OrderByDescending(order => order.ReferenceNumber);
                        break;
                    case PaymentInfoFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static PaymentInfoFields GetFieldEnum(string FieldValue)
        {
            return (PaymentInfoFields)Enum.Parse(typeof(PaymentInfoFields), FieldValue);
        }
    }
}
