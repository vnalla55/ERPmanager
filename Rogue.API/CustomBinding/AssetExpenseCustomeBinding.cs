using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class AssetExpenseCustomeBinding
    {
        public enum AssetExpenseFields
        {
            ExpenseTypeName,
            VendorName,
            Amount,
            Source,
            ExpenseDate
        }

        public static IQueryable<AssetExpenseViewModel> ApplyFiltering(this IQueryable<AssetExpenseViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AssetExpenseViewModel> ApplyFilter(IQueryable<AssetExpenseViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssetExpenseFields FilterEnum = (AssetExpenseFields)Enum.Parse(typeof(AssetExpenseFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AssetExpenseFields.ExpenseTypeName:
                    string ExpenseTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && o.ExpenseTypeName.Contains(ExpenseTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && !o.ExpenseTypeName.Contains(ExpenseTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && Equals(o.ExpenseTypeName, ExpenseTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && Equals(o.ExpenseTypeName, ExpenseTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && o.ExpenseTypeName.StartsWith(ExpenseTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ExpenseTypeName) && o.ExpenseTypeName.EndsWith(ExpenseTypeName) == true);
                            break;
                    }
                    break;
                case AssetExpenseFields.VendorName:
                    string VendorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.Contains(VendorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && !o.VendorName.Contains(VendorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, VendorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, VendorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.StartsWith(VendorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.EndsWith(VendorName) == true);
                            break;
                    }
                    break;
                case AssetExpenseFields.Amount:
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
                //case AssetExpenseFields.ExpenseDate:
                //	DateTime ExpenseDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                //	switch (filterDescriptor.OperatorType)
                //	{
                //		case (int)FilterOperatorType.IsEqualTo:
                //			source = source.Where(o => Equals(o.ExpenseDate.Date, ExpenseDate.Date) == true);
                //			break;
                //		case (int)FilterOperatorType.IsNotEqualTo:
                //			source = source.Where(o => Equals(o.ExpenseDate.Date, ExpenseDate.Date) == false);
                //			break;
                //		case (int)FilterOperatorType.IsGreaterThan:
                //			source = source.Where(o => o.ExpenseDate.Date > ExpenseDate.Date);
                //			break;
                //		case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                //			source = source.Where(o => o.ExpenseDate.Date >= ExpenseDate.Date);
                //			break;
                //		case (int)FilterOperatorType.IsLessThan:
                //			source = source.Where(o => o.ExpenseDate.Date < ExpenseDate.Date);
                //			break;
                //		case (int)FilterOperatorType.IsLessThanOrEqualTo:
                //			source = source.Where(o => o.ExpenseDate.Date <= ExpenseDate.Date);
                //			break;
                //		case (int)FilterOperatorType.IsNull:
                //			source = source.Where(o => o.ExpenseDate == null);
                //			break;
                //		case (int)FilterOperatorType.IsNotNull:
                //			source = source.Where(o => o.ExpenseDate != null);
                //			break;
                //	}
                //	break;

                case AssetExpenseFields.ExpenseDate:
                    DateTime expenseDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.ExpenseDate.HasValue && Equals(o.ExpenseDate.Value.Date, expenseDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.ExpenseDate.HasValue && Equals(o.ExpenseDate.Value.Date, expenseDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ExpenseDate.HasValue && o.ExpenseDate.Value.Date > expenseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ExpenseDate.HasValue && o.ExpenseDate.Value.Date >= expenseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ExpenseDate.HasValue && o.ExpenseDate.Value.Date < expenseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ExpenseDate.HasValue && o.ExpenseDate.Value.Date <= expenseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.ExpenseDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ExpenseDate.HasValue);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<AssetExpenseViewModel> ApplyPaging(this IQueryable<AssetExpenseViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AssetExpenseViewModel> ApplySorting(this IQueryable<AssetExpenseViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AssetExpenseViewModel> AddSortExpression(IQueryable<AssetExpenseViewModel> data, int sortDirection, string memberName)
        {
            AssetExpenseFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssetExpenseFields.ExpenseTypeName:
                        data = data.OrderBy(order => order.ExpenseTypeName);
                        break;
                    case AssetExpenseFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case AssetExpenseFields.Amount:
                        data = data.OrderBy(order => order.Amount);
                        break;
                    case AssetExpenseFields.Source:
                        data = data.OrderBy(order => order.Source);
                        break;
                    case AssetExpenseFields.ExpenseDate:
                        data = data.OrderBy(order => order.ExpenseDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssetExpenseFields.ExpenseTypeName:
                        data = data.OrderByDescending(order => order.ExpenseTypeName);
                        break;
                    case AssetExpenseFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case AssetExpenseFields.Amount:
                        data = data.OrderByDescending(order => order.Amount);
                        break;
                    case AssetExpenseFields.Source:
                        data = data.OrderByDescending(order => order.Source);
                        break;
                    case AssetExpenseFields.ExpenseDate:
                        data = data.OrderByDescending(order => order.ExpenseDate);
                        break;
                }
            }
            return data;
        }

        private static AssetExpenseFields GetFieldEnum(string FieldValue)
        {
            return (AssetExpenseFields)Enum.Parse(typeof(AssetExpenseFields), FieldValue);
        }
    }
}
