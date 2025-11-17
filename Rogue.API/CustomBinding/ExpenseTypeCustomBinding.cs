using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ExpenseTypeCustomBinding
    {
        public enum AssetFields
        {
            ExpenseTypeName
        }

        public static IQueryable<ExpenseTypeViewModel> ApplyFiltering(this IQueryable<ExpenseTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ExpenseTypeViewModel> ApplyFilter(IQueryable<ExpenseTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssetFields FilterEnum = (AssetFields)Enum.Parse(typeof(AssetFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AssetFields.ExpenseTypeName:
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
            }
            return source;
        }

        public static IQueryable<ExpenseTypeViewModel> ApplyPaging(this IQueryable<ExpenseTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ExpenseTypeViewModel> ApplySorting(this IQueryable<ExpenseTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ExpenseTypeViewModel> AddSortExpression(IQueryable<ExpenseTypeViewModel> data, int sortDirection, string memberName)
        {
            AssetFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssetFields.ExpenseTypeName:
                        data = data.OrderBy(order => order.ExpenseTypeName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssetFields.ExpenseTypeName:
                        data = data.OrderByDescending(order => order.ExpenseTypeName);
                        break;
                }
            }
            return data;
        }

        private static AssetFields GetFieldEnum(string FieldValue)
        {
            return (AssetFields)Enum.Parse(typeof(AssetFields), FieldValue);
        }
    }
}
