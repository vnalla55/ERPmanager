using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ExpenseCustomBinding
    {
        public enum ExpenseFields
        {
            CreatedByName,
            ExpenseTypeName,
            Reason,
            Amount,
            ApprovedStatus,
            ReferenceNo,
            ExpenseDate
        }

        public static IQueryable<ExpenseViewModel> ApplyFiltering(this IQueryable<ExpenseViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ExpenseViewModel> ApplyFilter(IQueryable<ExpenseViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ExpenseFields FilterEnum = (ExpenseFields)Enum.Parse(typeof(ExpenseFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ExpenseFields.CreatedByName:
                    string createdByName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && !o.CreatedByName.Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName, createdByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName, createdByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.StartsWith(createdByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.EndsWith(createdByName) == true);
                            break;
                    }
                    break;
                case ExpenseFields.ExpenseDate:
                    DateTime expenseDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ExpenseDate.Date, expenseDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ExpenseDate.Date, expenseDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ExpenseDate.Date.Date > expenseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ExpenseDate.Date.Date >= expenseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ExpenseDate.Date.Date < expenseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ExpenseDate.Date.Date <= expenseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ExpenseDate.Date == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ExpenseDate.Date != null);
                            break;
                    }
                    break;
                case ExpenseFields.ReferenceNo:
                    string referenceNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReferenceNo) && o.ReferenceNo.Contains(referenceNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReferenceNo) && !o.ReferenceNo.Contains(referenceNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReferenceNo) && Equals(o.ReferenceNo, referenceNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReferenceNo) && Equals(o.ReferenceNo, referenceNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReferenceNo) && o.ReferenceNo.StartsWith(referenceNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReferenceNo) && o.ReferenceNo.EndsWith(referenceNo) == true);
                            break;
                    }
                    break;
                case ExpenseFields.ExpenseTypeName:
                    string expenseTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && o.ExpenseTypeName.Contains(expenseTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && !o.ExpenseTypeName.Contains(expenseTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && Equals(o.ExpenseTypeName, expenseTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && Equals(o.ExpenseTypeName, expenseTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && o.ExpenseTypeName.StartsWith(expenseTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && o.ExpenseTypeName.EndsWith(expenseTypeName) == true);
                            break;
                    }
                    break;
                case ExpenseFields.Reason:
                    string reason = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.Contains(reason));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && !o.Reason.Contains(reason));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && Equals(o.Reason, reason) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && Equals(o.Reason, reason) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.StartsWith(reason) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.EndsWith(reason) == true);
                            break;
                    }
                    break;
                case ExpenseFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int expenseStatus = -1;
                    expenseStatus = status;
                    if (expenseStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
                case ExpenseFields.Amount:
                    decimal amount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Amount == amount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Amount > amount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Amount >= amount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Amount < amount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Amount <= amount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Amount != amount);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<ExpenseViewModel> ApplyPaging(this IQueryable<ExpenseViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ExpenseViewModel> ApplySorting(this IQueryable<ExpenseViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ExpenseViewModel> AddSortExpression(IQueryable<ExpenseViewModel> data, int sortDirection, string memberName)
        {
            ExpenseFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ExpenseFields.CreatedByName:
                        data = data.OrderBy(order => order.CreatedByName);
                        break;
                    case ExpenseFields.ExpenseDate:
                        data = data.OrderBy(order => order.ExpenseDate);
                        break;
                    case ExpenseFields.ExpenseTypeName:
                        data = data.OrderBy(order => order.ExpenseTypeName);
                        break;
                    case ExpenseFields.Reason:
                        data = data.OrderBy(order => order.Reason);
                        break;
                    case ExpenseFields.Amount:
                        data = data.OrderBy(order => order.Amount);
                        break;
                    case ExpenseFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ExpenseFields.CreatedByName:
                        data = data.OrderByDescending(order => order.CreatedByName);
                        break;
                    case ExpenseFields.ExpenseDate:
                        data = data.OrderByDescending(order => order.ExpenseDate);
                        break;
                    case ExpenseFields.ExpenseTypeName:
                        data = data.OrderByDescending(order => order.ExpenseTypeName);
                        break;
                    case ExpenseFields.Reason:
                        data = data.OrderByDescending(order => order.Reason);
                        break;
                    case ExpenseFields.Amount:
                        data = data.OrderByDescending(order => order.Amount);
                        break;
                    case ExpenseFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static ExpenseFields GetFieldEnum(string FieldValue)
        {
            return (ExpenseFields)Enum.Parse(typeof(ExpenseFields), FieldValue);
        }
    }
}
