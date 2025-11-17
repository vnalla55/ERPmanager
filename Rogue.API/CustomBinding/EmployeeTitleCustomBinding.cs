using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.JobClassTypeCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class EmployeeTitleCustomBinding
    {
        public enum EmployeeTitleFields
        {
            EmployeeTitleName,
            ApprovedStatus,
            ApprovedBy,
        }

        public static IQueryable<EmployeeTitleViewModel> ApplyFiltering(this IQueryable<EmployeeTitleViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<EmployeeTitleViewModel> ApplyFilter(IQueryable<EmployeeTitleViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            EmployeeTitleFields FilterEnum = (EmployeeTitleFields)Enum.Parse(typeof(EmployeeTitleFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case EmployeeTitleFields.EmployeeTitleName:
                    string paymentMethodName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && o.EmployeeTitleName.Contains(paymentMethodName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && !o.EmployeeTitleName.Contains(paymentMethodName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && Equals(o.EmployeeTitleName, paymentMethodName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && Equals(o.EmployeeTitleName, paymentMethodName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && o.EmployeeTitleName.StartsWith(paymentMethodName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeTitleName) && o.EmployeeTitleName.EndsWith(paymentMethodName) == true);
                            break;
                    }
                    break;
                case EmployeeTitleFields.ApprovedStatus:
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
                case EmployeeTitleFields.ApprovedBy:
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

        public static IQueryable<EmployeeTitleViewModel> ApplyPaging(this IQueryable<EmployeeTitleViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<EmployeeTitleViewModel> ApplySorting(this IQueryable<EmployeeTitleViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<EmployeeTitleViewModel> AddSortExpression(IQueryable<EmployeeTitleViewModel> data, int sortDirection, string memberName)
        {
            EmployeeTitleFields ExpressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (ExpressionFields)
                {
                    case EmployeeTitleFields.EmployeeTitleName:
                        data = data.OrderBy(order => order.EmployeeTitleName);
                        break;
                    case EmployeeTitleFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case EmployeeTitleFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            else
            {
                switch (ExpressionFields)
                {
                    case EmployeeTitleFields.EmployeeTitleName:
                        data = data.OrderByDescending(order => order.EmployeeTitleName);
                        break;
                    case EmployeeTitleFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case EmployeeTitleFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static EmployeeTitleFields GetUserFieldEnum(string FieldValue)
        {
            return (EmployeeTitleFields)Enum.Parse(typeof(EmployeeTitleFields), FieldValue);
        }
    }
}
