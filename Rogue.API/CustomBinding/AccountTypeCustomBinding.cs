using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class AccountTypeCustomBinding
    {
        public enum AccountTypeFields
        {
            AccountTypeName,
            IncomeTypeOrExpense
        }

        public static IQueryable<AccountTypeViewModel> ApplyFiltering(this IQueryable<AccountTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AccountTypeViewModel> ApplyFilter(IQueryable<AccountTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AccountTypeFields FilterEnum = (AccountTypeFields)Enum.Parse(typeof(AccountTypeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AccountTypeFields.AccountTypeName:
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
                case AccountTypeFields.IncomeTypeOrExpense:
                    string incomeTypeOrExpense = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpense) && o.IncomeTypeOrExpense.Contains(incomeTypeOrExpense));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpense) && !o.IncomeTypeOrExpense.Contains(incomeTypeOrExpense));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpense) && Equals(o.IncomeTypeOrExpense, incomeTypeOrExpense) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpense) && Equals(o.IncomeTypeOrExpense, incomeTypeOrExpense) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpense) && o.IncomeTypeOrExpense.StartsWith(incomeTypeOrExpense) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IncomeTypeOrExpense) && o.IncomeTypeOrExpense.EndsWith(incomeTypeOrExpense) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<AccountTypeViewModel> ApplyPaging(this IQueryable<AccountTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AccountTypeViewModel> ApplySorting(this IQueryable<AccountTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AccountTypeViewModel> AddSortExpression(IQueryable<AccountTypeViewModel> data, int sortDirection, string memberName)
        {
            AccountTypeFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AccountTypeFields.AccountTypeName:
                        data = data.OrderBy(order => order.AccountTypeName);
                        break;
                    case AccountTypeFields.IncomeTypeOrExpense:
                        data = data.OrderBy(order => order.IncomeTypeOrExpense);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AccountTypeFields.AccountTypeName:
                        data = data.OrderByDescending(order => order.AccountTypeName);
                        break;
                    case AccountTypeFields.IncomeTypeOrExpense:
                        data = data.OrderByDescending(order => order.IncomeTypeOrExpense);
                        break;
                }
            }
            return data;
        }

        private static AccountTypeFields GetFieldEnum(string FieldValue)
        {
            return (AccountTypeFields)Enum.Parse(typeof(AccountTypeFields), FieldValue);
        }
    }
}
