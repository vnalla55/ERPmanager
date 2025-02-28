using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ItemListCustomBinding
    {
        public enum ItemListFields
        {
            ItemName,
            GLCodeIdIncome,
            GLCodeExpenseNonBillable,
            SerialNumber,
            StockedItems,
            StatusText,
            AttachToCustomerRate,
            IsTaxable,
            ApprovedStatus
        }

        public static IQueryable<ItemListViewModel> ApplyFiltering(this IQueryable<ItemListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ItemListViewModel> ApplyFilter(IQueryable<ItemListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ItemListFields filterEnum = (ItemListFields)Enum.Parse(typeof(ItemListFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case ItemListFields.ItemName:
                    string itemCodeName = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(itemCodeName))
                    {
                        itemCodeName = itemCodeName.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.ToLower().Contains(itemCodeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && !o.ItemName.ToLower().Contains(itemCodeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && Equals(o.ItemName.ToLower(), itemCodeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && Equals(o.ItemName.ToLower(), itemCodeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.ToLower().StartsWith(itemCodeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemName) && o.ItemName.ToLower().EndsWith(itemCodeName) == true);
                            break;
                    }
                    break;
                case ItemListFields.GLCodeIdIncome:
                    string glCodeIncome = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(glCodeIncome))
                    {
                        glCodeIncome = glCodeIncome.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeIdIncome) && o.GLCodeIdIncome.ToLower().Contains(glCodeIncome));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeIdIncome) && !o.GLCodeIdIncome.ToLower().Contains(glCodeIncome));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeIdIncome) && Equals(o.GLCodeIdIncome.ToLower(), glCodeIncome) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeIdIncome) && Equals(o.GLCodeIdIncome.ToLower(), glCodeIncome) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeIdIncome) && o.GLCodeIdIncome.ToLower().StartsWith(glCodeIncome) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeIdIncome) && o.GLCodeIdIncome.ToLower().EndsWith(glCodeIncome) == true));
                            break;
                    }
                    break;
                case ItemListFields.GLCodeExpenseNonBillable:
                    string glCodeExpense = Convert.ToString(filterDescriptor.Value);
                    if (!string.IsNullOrEmpty(glCodeExpense))
                    {
                        glCodeExpense = glCodeExpense.ToLower();
                    }
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && o.GLCodeExpenseNonBillable.ToLower().Contains(glCodeExpense));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && !o.GLCodeExpenseNonBillable.ToLower().Contains(glCodeExpense));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && Equals(o.GLCodeExpenseNonBillable.ToLower(), glCodeExpense) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && Equals(o.GLCodeExpenseNonBillable.ToLower(), glCodeExpense) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && o.GLCodeExpenseNonBillable.ToLower().StartsWith(glCodeExpense) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.GLCodeExpenseNonBillable) && o.GLCodeExpenseNonBillable.ToLower().EndsWith(glCodeExpense) == true));
                            break;
                    }
                    break;
                case ItemListFields.ApprovedStatus:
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
                case ItemListFields.StatusText:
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

        public static IQueryable<ItemListViewModel> ApplyPaging(this IQueryable<ItemListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ItemListViewModel> ApplySorting(this IQueryable<ItemListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ItemListViewModel> AddSortExpression(IQueryable<ItemListViewModel> data, int sortDirection, string memberName)
        {
            ItemListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ItemListFields.ItemName:
                        data = data.OrderBy(order => order.ItemName);
                        break;
                    case ItemListFields.GLCodeIdIncome:
                        data = data.OrderBy(order => order.GLCodeIdIncome);
                        break;
                    case ItemListFields.GLCodeExpenseNonBillable:
                        data = data.OrderBy(order => order.GLCodeExpenseNonBillable);
                        break;
                    case ItemListFields.SerialNumber:
                        data = data.OrderBy(order => order.SerialNumber);
                        break;
                    case ItemListFields.StockedItems:
                        data = data.OrderBy(order => order.StockedItems);
                        break;
                    case ItemListFields.AttachToCustomerRate:
                        data = data.OrderBy(order => order.AttachToCustomerRate);
                        break;
                    case ItemListFields.IsTaxable:
                        data = data.OrderBy(order => order.IsTaxable);
                        break;
                    case ItemListFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case ItemListFields.StatusText:
                        data = data.OrderBy(order => order.StatusText);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ItemListFields.ItemName:
                        data = data.OrderByDescending(order => order.ItemName);
                        break;
                    case ItemListFields.GLCodeIdIncome:
                        data = data.OrderByDescending(order => order.GLCodeIdIncome);
                        break;
                    case ItemListFields.GLCodeExpenseNonBillable:
                        data = data.OrderByDescending(order => order.GLCodeExpenseNonBillable);
                        break;
                    case ItemListFields.SerialNumber:
                        data = data.OrderByDescending(order => order.SerialNumber);
                        break;
                    case ItemListFields.StockedItems:
                        data = data.OrderByDescending(order => order.StockedItems);
                        break;
                    case ItemListFields.AttachToCustomerRate:
                        data = data.OrderByDescending(order => order.AttachToCustomerRate);
                        break;
                    case ItemListFields.IsTaxable:
                        data = data.OrderByDescending(order => order.IsTaxable);
                        break;
                    case ItemListFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case ItemListFields.StatusText:
                        data = data.OrderByDescending(order => order.StatusText);
                        break;
                }
            }
            return data;
        }

        private static ItemListFields GetFieldEnum(string FieldValue)
        {
            return (ItemListFields)Enum.Parse(typeof(ItemListFields), FieldValue);
        }
    }
}
