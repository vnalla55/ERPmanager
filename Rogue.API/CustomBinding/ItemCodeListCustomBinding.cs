using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ItemCodeListCustomBinding
    {
        public enum ItemCodeListFields
        {
            ItemCodeName,
            ItemName,
            ItemDescription,
            //ItemCategoryName,
            ItemCategoryFullQualifiedName,
            ItemClassName,
            GLCodeIncome,
            GLCodeExpense,
            GLCodeExpenseNonBillable,
            StatusText,
            ApprovedStatus
        }

        public static IQueryable<ItemCodeListViewModel> ApplyFiltering(this IQueryable<ItemCodeListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ItemCodeListViewModel> ApplyFilter(IQueryable<ItemCodeListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ItemCodeListFields filterEnum = (ItemCodeListFields)Enum.Parse(typeof(ItemCodeListFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case ItemCodeListFields.ItemCodeName:
                    string itemCodeName = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(itemCodeName))
                    {
                        itemCodeName = itemCodeName.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && o.ItemCodeName.ToLower().Contains(itemCodeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && !o.ItemCodeName.ToLower().Contains(itemCodeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && Equals(o.ItemCodeName.ToLower(), itemCodeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && Equals(o.ItemCodeName.ToLower(), itemCodeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && o.ItemCodeName.ToLower().StartsWith(itemCodeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCodeName) && o.ItemCodeName.ToLower().EndsWith(itemCodeName) == true);
                            break;
                    }
                    break;

                case ItemCodeListFields.ItemName:
                    string itemName = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(itemName))
                    {
                        itemName = itemName.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.ToLower().Contains(itemName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && !o.ItemName.ToLower().Contains(itemName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && Equals(o.ItemName.ToLower(), itemName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && Equals(o.ItemName.ToLower(), itemName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.ToLower().StartsWith(itemName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.ToLower().EndsWith(itemName) == true);
                            break;
                    }
                    break;
                case ItemCodeListFields.ItemDescription:
                    string itemDescription = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(itemDescription))
                    {
                        itemDescription = itemDescription.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.ToLower().Contains(itemDescription));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && !o.ItemDescription.ToLower().Contains(itemDescription));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && Equals(o.ItemDescription.ToLower(), itemDescription) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && Equals(o.ItemDescription.ToLower(), itemDescription) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.ToLower().StartsWith(itemDescription) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.ToLower().EndsWith(itemDescription) == true);
                            break;
                    }
                    break;
                case ItemCodeListFields.ItemCategoryFullQualifiedName:
                    string itemCategoryName = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(itemCategoryName))
                    {
                        itemCategoryName = itemCategoryName.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryFullQualifiedName) && o.ItemCategoryFullQualifiedName.ToLower().Contains(itemCategoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryFullQualifiedName) && !o.ItemCategoryFullQualifiedName.ToLower().Contains(itemCategoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryFullQualifiedName) && Equals(o.ItemCategoryFullQualifiedName.ToLower(), itemCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryFullQualifiedName) && Equals(o.ItemCategoryFullQualifiedName.ToLower(), itemCategoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryFullQualifiedName) && o.ItemCategoryFullQualifiedName.ToLower().StartsWith(itemCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryFullQualifiedName) && o.ItemCategoryFullQualifiedName.ToLower().EndsWith(itemCategoryName) == true);
                            break;
                    }
                    break;
                //case ItemCodeListFields.ItemCategoryName:
                //    string itemCategoryName = Convert.ToString(filterDescriptor.Value);
                //    switch (filterDescriptor.OperatorType)
                //    {
                //        case (int)FilterOperatorType.Contains:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.Contains(itemCategoryName));
                //            break;
                //        case (int)FilterOperatorType.DoesNotContain:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && !o.ItemCategoryName.Contains(itemCategoryName));
                //            break;
                //        case (int)FilterOperatorType.IsEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && Equals(o.ItemCategoryName, itemCategoryName) == true);
                //            break;
                //        case (int)FilterOperatorType.IsNotEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && Equals(o.ItemCategoryName, itemCategoryName) == false);
                //            break;
                //        case (int)FilterOperatorType.StartsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.StartsWith(itemCategoryName) == true);
                //            break;
                //        case (int)FilterOperatorType.EndsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemCategoryName) && o.ItemCategoryName.EndsWith(itemCategoryName) == true);
                //            break;
                //    }
                //    break;
                case ItemCodeListFields.ItemClassName:
                    string itemClassName = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(itemClassName))
                    {
                        itemClassName = itemClassName.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.ToLower().Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && !o.ItemClassName.ToLower().Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName.ToLower(), itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && Equals(o.ItemClassName.ToLower(), itemClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.ToLower().StartsWith(itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClassName) && o.ItemClassName.ToLower().EndsWith(itemClassName) == true);
                            break;
                    }
                    break;
                case ItemCodeListFields.GLCodeIncome:
                    string glCodeIncome = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(glCodeIncome))
                    {
                        glCodeIncome = glCodeIncome.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeIncome) && o.GLCodeIncome.ToLower().Contains(glCodeIncome));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeIncome) && !o.GLCodeIncome.ToLower().Contains(glCodeIncome));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeIncome) && Equals(o.GLCodeIncome.ToLower(), glCodeIncome) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeIncome) && Equals(o.GLCodeIncome.ToLower(), glCodeIncome) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeIncome) && o.GLCodeIncome.ToLower().StartsWith(glCodeIncome) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeIncome) && o.GLCodeIncome.ToLower().EndsWith(glCodeIncome) == true));
                            break;
                    }
                    break;
                case ItemCodeListFields.GLCodeExpense:
                    string glCodeExpense = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(glCodeExpense))
                    {
                        glCodeExpense = glCodeExpense.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeExpense) && o.GLCodeExpense.ToLower().Contains(glCodeExpense));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeExpense) && !o.GLCodeExpense.ToLower().Contains(glCodeExpense));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpense) && Equals(o.GLCodeExpense.ToLower(), glCodeExpense) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpense) && Equals(o.GLCodeExpense.ToLower(), glCodeExpense) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpense) && o.GLCodeExpense.ToLower().StartsWith(glCodeExpense) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpense) && o.GLCodeExpense.ToLower().EndsWith(glCodeExpense) == true));
                            break;
                    }
                    break;
                case ItemCodeListFields.GLCodeExpenseNonBillable:
                    string gLCodeExpenseNonBillable = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(gLCodeExpenseNonBillable))
                    {
                        gLCodeExpenseNonBillable = gLCodeExpenseNonBillable.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && o.GLCodeExpenseNonBillable.ToLower().Contains(gLCodeExpenseNonBillable));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && !o.GLCodeExpenseNonBillable.ToLower().Contains(gLCodeExpenseNonBillable));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && Equals(o.GLCodeExpenseNonBillable.ToLower(), gLCodeExpenseNonBillable) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && Equals(o.GLCodeExpenseNonBillable.ToLower(), gLCodeExpenseNonBillable) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && o.GLCodeExpenseNonBillable.ToLower().StartsWith(gLCodeExpenseNonBillable) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && o.GLCodeExpenseNonBillable.ToLower().EndsWith(gLCodeExpenseNonBillable) == true));
                            break;
                    }
                    break;
                case ItemCodeListFields.ApprovedStatus:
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
                case ItemCodeListFields.StatusText:
                    var status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int activeStatus = -1;
                    activeStatus = status;
                    if (activeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.Status == status);
                                break;
                        }
                    break;
            }
            return source;
        }

        public static IQueryable<ItemCodeListViewModel> ApplyPaging(this IQueryable<ItemCodeListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ItemCodeListViewModel> ApplySorting(this IQueryable<ItemCodeListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ItemCodeListViewModel> AddSortExpression(IQueryable<ItemCodeListViewModel> data, int sortDirection, string memberName)
        {
            ItemCodeListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ItemCodeListFields.ItemCodeName:
                        data = data.OrderBy(order => order.ItemCodeName);
                        break;
                    case ItemCodeListFields.ItemName:
                        data = data.OrderBy(order => order.ItemName);
                        break;
                    case ItemCodeListFields.ItemDescription:
                        data = data.OrderBy(order => order.ItemDescription);
                        break;
                    case ItemCodeListFields.ItemCategoryFullQualifiedName:
                        data = data.OrderBy(order => order.ItemCategoryFullQualifiedName);
                        break;
                    //case ItemCodeListFields.ItemCategoryName:
                    //    data = data.OrderBy(order => order.ItemCategoryName);
                    //    break;
                    case ItemCodeListFields.ItemClassName:
                        data = data.OrderBy(order => order.ItemClassName);
                        break;
                    case ItemCodeListFields.GLCodeIncome:
                        data = data.OrderBy(order => order.GLCodeIncome);
                        break;
                    case ItemCodeListFields.GLCodeExpense:
                        data = data.OrderBy(order => order.GLCodeExpense);
                        break;
                    case ItemCodeListFields.GLCodeExpenseNonBillable:
                        data = data.OrderBy(order => order.GLCodeExpenseNonBillable);
                        break;
                    case ItemCodeListFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case ItemCodeListFields.StatusText:
                        data = data.OrderBy(order => order.StatusText);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ItemCodeListFields.ItemCodeName:
                        data = data.OrderByDescending(order => order.ItemCodeName);
                        break;
                    case ItemCodeListFields.ItemName:
                        data = data.OrderByDescending(order => order.ItemName);
                        break;
                    case ItemCodeListFields.ItemDescription:
                        data = data.OrderByDescending(order => order.ItemDescription);
                        break;
                    case ItemCodeListFields.ItemCategoryFullQualifiedName:
                        data = data.OrderByDescending(order => order.ItemCategoryFullQualifiedName);
                        break; 
                    //case ItemCodeListFields.ItemCategoryName:
                    //    data = data.OrderByDescending(order => order.ItemCategoryName);
                    //    break;
                    case ItemCodeListFields.ItemClassName:
                        data = data.OrderByDescending(order => order.ItemClassName);
                        break;
                    case ItemCodeListFields.GLCodeIncome:
                        data = data.OrderByDescending(order => order.GLCodeIncome);
                        break;
                    case ItemCodeListFields.GLCodeExpense:
                        data = data.OrderByDescending(order => order.GLCodeExpense);
                        break;
                    case ItemCodeListFields.GLCodeExpenseNonBillable:
                        data = data.OrderByDescending(order => order.GLCodeExpenseNonBillable);
                        break;
                    case ItemCodeListFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case ItemCodeListFields.StatusText:
                        data = data.OrderByDescending(order => order.StatusText);
                        break;
                }
            }
            return data;
        }

        private static ItemCodeListFields GetFieldEnum(string FieldValue)
        {
            return (ItemCodeListFields)Enum.Parse(typeof(ItemCodeListFields), FieldValue);
        }
    }
}
