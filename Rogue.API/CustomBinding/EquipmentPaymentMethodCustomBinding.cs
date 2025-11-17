using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.EmployeeTitleCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class EquipmentPaymentMethodCustomBinding
    {
        public enum EquipmentPaymentMethodFields
        {
            PaymentMethodName,
            CreatedDate,
            PaymentLocationName,
            Note,
            ApprovedStatus,
            ApprovedBy,
        }

        public static IQueryable<EquipmentPaymentMethodViewModel> ApplyFiltering(this IQueryable<EquipmentPaymentMethodViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<EquipmentPaymentMethodViewModel> ApplyFilter(IQueryable<EquipmentPaymentMethodViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            EquipmentPaymentMethodFields FilterEnum = (EquipmentPaymentMethodFields)Enum.Parse(typeof(EquipmentPaymentMethodFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case EquipmentPaymentMethodFields.PaymentMethodName:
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
                case EquipmentPaymentMethodFields.PaymentLocationName:
                    string paymentLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentLocationName) && o.PaymentLocationName.Contains(paymentLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentLocationName) && !o.PaymentLocationName.Contains(paymentLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentLocationName) && Equals(o.PaymentLocationName, paymentLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentLocationName) && Equals(o.PaymentLocationName, paymentLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentLocationName) && o.PaymentLocationName.StartsWith(paymentLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PaymentLocationName) && o.PaymentLocationName.EndsWith(paymentLocationName) == true);
                            break;
                    }
                    break;
                case EquipmentPaymentMethodFields.Note:
                    string note = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.Contains(note));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && !o.Note.Contains(note));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && Equals(o.Note, note) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && Equals(o.Note, note) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.StartsWith(note) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.EndsWith(note) == true);
                            break;
                    }
                    break;
                case EquipmentPaymentMethodFields.CreatedDate:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CreatedDate.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CreatedDate.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CreatedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CreatedDate != null);
                            break;
                    }
                    break;
                case EquipmentPaymentMethodFields.ApprovedStatus:
                    int approvedstatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int itemCodeStatus = -1;
                    itemCodeStatus = approvedstatus;
                    if (itemCodeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedstatus);
                                break;
                        }
                    break;
                case EquipmentPaymentMethodFields.ApprovedBy:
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
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, approvedBy) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, approvedBy) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.StartsWith(approvedBy) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.EndsWith(approvedBy) == true));
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<EquipmentPaymentMethodViewModel> ApplyPaging(this IQueryable<EquipmentPaymentMethodViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<EquipmentPaymentMethodViewModel> ApplySorting(this IQueryable<EquipmentPaymentMethodViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<EquipmentPaymentMethodViewModel> AddSortExpression(IQueryable<EquipmentPaymentMethodViewModel> data, int sortDirection, string memberName)
        {
            EquipmentPaymentMethodFields ExpressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (ExpressionFields)
                {
                    case EquipmentPaymentMethodFields.PaymentMethodName:
                        data = data.OrderBy(order => order.PaymentMethodName);
                        break;
                    case EquipmentPaymentMethodFields.Note:
                        data = data.OrderBy(order => order.Note);
                        break;
                    case EquipmentPaymentMethodFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case EquipmentPaymentMethodFields.PaymentLocationName:
                        data = data.OrderBy(order => order.PaymentLocationName);
                        break;
                    case EquipmentPaymentMethodFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case EquipmentPaymentMethodFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            else
            {
                switch (ExpressionFields)
                {
                    case EquipmentPaymentMethodFields.PaymentMethodName:
                        data = data.OrderByDescending(order => order.PaymentMethodName);
                        break;
                    case EquipmentPaymentMethodFields.Note:
                        data = data.OrderByDescending(order => order.Note);
                        break;
                    case EquipmentPaymentMethodFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case EquipmentPaymentMethodFields.PaymentLocationName:
                        data = data.OrderByDescending(order => order.PaymentLocationName);
                        break;
                    case EquipmentPaymentMethodFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case EquipmentPaymentMethodFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static EquipmentPaymentMethodFields GetFieldEnum(string FieldValue)
        {
            return (EquipmentPaymentMethodFields)Enum.Parse(typeof(EquipmentPaymentMethodFields), FieldValue);
        }
    }
}
