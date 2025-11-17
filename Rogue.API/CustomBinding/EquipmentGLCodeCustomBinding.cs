using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.DepartmentCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class EquipmentGLCodeCustomBinding
    {
        public enum EquipmentGLCodeFields
        {
            GLCode,
            GLName,
            AccountTypeName,
            SubTypeName,
            AccountDetailTypeName,
            IncomeTypeOrExpenseType,
            ApprovedStatus,
            ApprovedBy,
        }

        public static IQueryable<EquipmentGLCodeViewModel> ApplyFiltering(this IQueryable<EquipmentGLCodeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<EquipmentGLCodeViewModel> ApplyFilter(IQueryable<EquipmentGLCodeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            EquipmentGLCodeFields FilterEnum = (EquipmentGLCodeFields)Enum.Parse(typeof(EquipmentGLCodeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case EquipmentGLCodeFields.GLCode:
                    string GLCode = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.Contains(GLCode));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && !o.GLCode.Contains(GLCode));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && Equals(o.GLCode, GLCode) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && Equals(o.GLCode, GLCode) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.StartsWith(GLCode) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.EndsWith(GLCode) == true);
                            break;
                    }
                    break;
                case EquipmentGLCodeFields.GLName:
                    string Note = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLName) && o.GLName.Contains(Note));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLName) && !o.GLName.Contains(Note));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLName) && Equals(o.GLName, Note) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLName) && Equals(o.GLName, Note) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLName) && o.GLName.StartsWith(Note) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLName) && o.GLName.EndsWith(Note) == true);
                            break;
                    }
                    break;
                case EquipmentGLCodeFields.AccountTypeName:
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
                case EquipmentGLCodeFields.SubTypeName:
                    string subTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubTypeName) && o.SubTypeName.Contains(subTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubTypeName) && !o.SubTypeName.Contains(subTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubTypeName) && Equals(o.SubTypeName, subTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubTypeName) && Equals(o.SubTypeName, subTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubTypeName) && o.SubTypeName.StartsWith(subTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubTypeName) && o.SubTypeName.EndsWith(subTypeName) == true);
                            break;
                    }
                    break;
                case EquipmentGLCodeFields.IncomeTypeOrExpenseType:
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
                case EquipmentGLCodeFields.AccountDetailTypeName:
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
                case EquipmentGLCodeFields.ApprovedStatus:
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
                case EquipmentGLCodeFields.ApprovedBy:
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

        public static IQueryable<EquipmentGLCodeViewModel> ApplyPaging(this IQueryable<EquipmentGLCodeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<EquipmentGLCodeViewModel> ApplySorting(this IQueryable<EquipmentGLCodeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<EquipmentGLCodeViewModel> AddSortExpression(IQueryable<EquipmentGLCodeViewModel> data, int sortDirection, string memberName)
        {
            EquipmentGLCodeFields ExpressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (ExpressionFields)
                {
                    case EquipmentGLCodeFields.GLCode:
                        data = data.OrderBy(order => order.GLCode);
                        break;
                    case EquipmentGLCodeFields.GLName:
                        data = data.OrderBy(order => order.GLName);
                        break;
                    case EquipmentGLCodeFields.AccountTypeName:
                        data = data.OrderBy(order => order.AccountTypeName);
                        break;
                    case EquipmentGLCodeFields.SubTypeName:
                        data = data.OrderBy(order => order.SubTypeName);
                        break;
                    case EquipmentGLCodeFields.AccountDetailTypeName:
                        data = data.OrderBy(order => order.AccountDetailTypeName);
                        break;
                    case EquipmentGLCodeFields.IncomeTypeOrExpenseType:
                        data = data.OrderBy(order => order.IncomeTypeOrExpenseType);
                        break;
                    case EquipmentGLCodeFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case EquipmentGLCodeFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;

                }
            }
            else
            {
                switch (ExpressionFields)
                {
                    case EquipmentGLCodeFields.GLCode:
                        data = data.OrderByDescending(order => order.GLCode);
                        break;
                    case EquipmentGLCodeFields.GLName:
                        data = data.OrderByDescending(order => order.GLName);
                        break;
                    case EquipmentGLCodeFields.AccountTypeName:
                        data = data.OrderByDescending(order => order.AccountTypeName);
                        break;
                    case EquipmentGLCodeFields.SubTypeName:
                        data = data.OrderByDescending(order => order.SubTypeName);
                        break;
                    case EquipmentGLCodeFields.AccountDetailTypeName:
                        data = data.OrderByDescending(order => order.AccountDetailTypeName);
                        break;
                    case EquipmentGLCodeFields.IncomeTypeOrExpenseType:
                        data = data.OrderByDescending(order => order.IncomeTypeOrExpenseType);
                        break;
                    case EquipmentGLCodeFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case EquipmentGLCodeFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static EquipmentGLCodeFields GetFieldEnum(string FieldValue)
        {
            return (EquipmentGLCodeFields)Enum.Parse(typeof(EquipmentGLCodeFields), FieldValue);
        }
    }
}
