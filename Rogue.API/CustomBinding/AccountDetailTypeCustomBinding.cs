using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class AccountDetailTypeCustomBinding
    {
        public enum AccountDetailTypeFields
        {
            AccountDetailTypeName,
            AccountTypeName,
            IncomeTypeOrExpenseType
        }

        public static IQueryable<AccountDetailTypeViewModel> ApplyFiltering(this IQueryable<AccountDetailTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AccountDetailTypeViewModel> ApplyFilter(IQueryable<AccountDetailTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AccountDetailTypeFields FilterEnum = (AccountDetailTypeFields)Enum.Parse(typeof(AccountDetailTypeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AccountDetailTypeFields.AccountDetailTypeName:
                    string accountDetailTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountDetailTypeName) && o.AccountDetailTypeName.Contains(accountDetailTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountDetailTypeName) && !o.AccountDetailTypeName.Contains(accountDetailTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountDetailTypeName) && Equals(o.AccountDetailTypeName, accountDetailTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountDetailTypeName) && Equals(o.AccountDetailTypeName, accountDetailTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountDetailTypeName) && o.AccountDetailTypeName.StartsWith(accountDetailTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountDetailTypeName) && o.AccountDetailTypeName.EndsWith(accountDetailTypeName) == true);
                            break;
                    }
                    break;
                case AccountDetailTypeFields.AccountTypeName:
                    string accountTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountTypeName) && o.AccountTypeName.Contains(accountTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountTypeName) && !o.AccountTypeName.Contains(accountTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountTypeName) && Equals(o.AccountTypeName, accountTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountTypeName) && Equals(o.AccountTypeName, accountTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountTypeName) && o.AccountTypeName.StartsWith(accountTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AccountTypeName) && o.AccountTypeName.EndsWith(accountTypeName) == true);
                            break;
                    }
                    break;
                case AccountDetailTypeFields.IncomeTypeOrExpenseType:
                    string incomeTypeOrExpenseType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpenseType) && o.IncomeTypeOrExpenseType.Contains(incomeTypeOrExpenseType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpenseType) && !o.IncomeTypeOrExpenseType.Contains(incomeTypeOrExpenseType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpenseType) && Equals(o.IncomeTypeOrExpenseType, incomeTypeOrExpenseType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpenseType) && Equals(o.IncomeTypeOrExpenseType, incomeTypeOrExpenseType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpenseType) && o.IncomeTypeOrExpenseType.StartsWith(incomeTypeOrExpenseType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpenseType) && o.IncomeTypeOrExpenseType.EndsWith(incomeTypeOrExpenseType) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<AccountDetailTypeViewModel> ApplyPaging(this IQueryable<AccountDetailTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AccountDetailTypeViewModel> ApplySorting(this IQueryable<AccountDetailTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AccountDetailTypeViewModel> AddSortExpression(IQueryable<AccountDetailTypeViewModel> data, int sortDirection, string memberName)
        {
            AccountDetailTypeFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AccountDetailTypeFields.AccountDetailTypeName:
                        data = data.OrderBy(order => order.AccountDetailTypeName);
                        break;
                    case AccountDetailTypeFields.AccountTypeName:
                        data = data.OrderBy(order => order.AccountTypeName);
                        break;
                    case AccountDetailTypeFields.IncomeTypeOrExpenseType:
                        data = data.OrderBy(order => order.IncomeTypeOrExpenseType);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AccountDetailTypeFields.AccountDetailTypeName:
                        data = data.OrderByDescending(order => order.AccountDetailTypeName);
                        break;
                    case AccountDetailTypeFields.AccountTypeName:
                        data = data.OrderByDescending(order => order.AccountTypeName);
                        break;
                    case AccountDetailTypeFields.IncomeTypeOrExpenseType:
                        data = data.OrderByDescending(order => order.IncomeTypeOrExpenseType);
                        break;
                }
            }
            return data;
        }

        private static AccountDetailTypeFields GetFieldEnum(string FieldValue)
        {
            return (AccountDetailTypeFields)Enum.Parse(typeof(AccountDetailTypeFields), FieldValue);
        }
    }
}
