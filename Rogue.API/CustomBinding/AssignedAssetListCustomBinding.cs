using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.POListViewModelCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class AssignedAssetListCustomBinding
    {
        public enum AssignedAssetListFields
        {
            AssignAssetNo,
            PurchaseOrderNo,
            ItemDescription,
            AssetCategory,
            DepartmentName,
            AssignmentTypeName,
            AssignedTo,
            AssignedQty,
            CurrentAdmin,
            IsBillableAsset,
            ReceiveDate
        }

        public static IQueryable<AssignedAssetListViewModel> ApplyFiltering(this IQueryable<AssignedAssetListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AssignedAssetListViewModel> ApplyFilter(IQueryable<AssignedAssetListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssignedAssetListFields FilterEnum = (AssignedAssetListFields)Enum.Parse(typeof(AssignedAssetListFields), filterDescriptor.Field);
            switch (FilterEnum)
            {

                case AssignedAssetListFields.AssignAssetNo:
                    string assignAssetNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && o.AssignAssetNo.Contains(assignAssetNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && !o.AssignAssetNo.Contains(assignAssetNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && Equals(o.AssignAssetNo, assignAssetNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && Equals(o.AssignAssetNo, assignAssetNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && o.AssignAssetNo.StartsWith(assignAssetNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignAssetNo) && o.AssignAssetNo.EndsWith(assignAssetNo) == true);
                            break;
                    }
                    break;
                case AssignedAssetListFields.ItemDescription:
                    string itemDescription = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.Contains(itemDescription));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && !o.ItemDescription.Contains(itemDescription));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && Equals(o.ItemDescription, itemDescription) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && Equals(o.ItemDescription, itemDescription) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.StartsWith(itemDescription) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ItemDescription) && o.ItemDescription.EndsWith(itemDescription) == true);
                            break;
                    }
                    break;
                case AssignedAssetListFields.AssetCategory:
                    string assetClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategory) && o.AssetCategory.Contains(assetClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategory) && !o.AssetCategory.Contains(assetClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategory) && Equals(o.AssetCategory, assetClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategory) && Equals(o.AssetCategory, assetClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategory) && o.AssetCategory.StartsWith(assetClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategory) && o.AssetCategory.EndsWith(assetClassName) == true);
                            break;
                    }
                    break;
                case AssignedAssetListFields.DepartmentName:
                    string departmentName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.Contains(departmentName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && !o.DepartmentName.Contains(departmentName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, departmentName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, departmentName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.StartsWith(departmentName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.EndsWith(departmentName) == true);
                            break;
                    }
                    break;
                case AssignedAssetListFields.AssignmentTypeName:
                    string assignmentTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && o.AssignmentTypeName.Contains(assignmentTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && !o.AssignmentTypeName.Contains(assignmentTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && Equals(o.AssignmentTypeName, assignmentTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && Equals(o.AssignmentTypeName, assignmentTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && o.AssignmentTypeName.StartsWith(assignmentTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && o.AssignmentTypeName.EndsWith(assignmentTypeName) == true);
                            break;
                    }
                    break;
                case AssignedAssetListFields.AssignedTo:
                    string assignedTo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedTo) && !o.AssignedTo.Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo, assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo, assignedTo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.StartsWith(assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.EndsWith(assignedTo) == true);
                            break;
                    }
                    break;
                case AssignedAssetListFields.CurrentAdmin:
                    string currentAdmin = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CurrentAdmin) && o.CurrentAdmin.Contains(currentAdmin));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CurrentAdmin) && !o.CurrentAdmin.Contains(currentAdmin));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CurrentAdmin) && Equals(o.CurrentAdmin, currentAdmin) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CurrentAdmin) && Equals(o.CurrentAdmin, currentAdmin) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CurrentAdmin) && o.CurrentAdmin.StartsWith(currentAdmin) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CurrentAdmin) && o.CurrentAdmin.EndsWith(currentAdmin) == true);
                            break;
                    }
                    break;
                case AssignedAssetListFields.IsBillableAsset:
                    string isBillableAsset = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IsBillableAsset) && o.IsBillableAsset.Contains(isBillableAsset));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IsBillableAsset) && !o.IsBillableAsset.Contains(isBillableAsset));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IsBillableAsset) && Equals(o.IsBillableAsset, isBillableAsset) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IsBillableAsset) && Equals(o.IsBillableAsset, isBillableAsset) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IsBillableAsset) && o.IsBillableAsset.StartsWith(isBillableAsset) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.IsBillableAsset) && o.IsBillableAsset.EndsWith(isBillableAsset) == true);
                            break;
                    }
                    break;
                case AssignedAssetListFields.AssignedQty:
                    decimal assignedQty = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.AssignedQty == assignedQty);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.AssignedQty > assignedQty);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.AssignedQty >= assignedQty);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.AssignedQty < assignedQty);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.AssignedQty <= assignedQty);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.AssignedQty != assignedQty);
                            break;
                    }
                    break;
                case AssignedAssetListFields.ReceiveDate:
                    DateTime requestDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ReceiveDate.Value.Date, requestDate) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ReceiveDate.Value.Date, requestDate) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ReceiveDate.Value.Date > requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ReceiveDate.Value.Date >= requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ReceiveDate.Value.Date < requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ReceiveDate.Value.Date <= requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ReceiveDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ReceiveDate != null);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<AssignedAssetListViewModel> ApplyPaging(this IQueryable<AssignedAssetListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AssignedAssetListViewModel> ApplySorting(this IQueryable<AssignedAssetListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AssignedAssetListViewModel> AddSortExpression(IQueryable<AssignedAssetListViewModel> data, int sortDirection, string memberName)
        {
            AssignedAssetListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssignedAssetListFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case AssignedAssetListFields.ItemDescription:
                        data = data.OrderBy(order => order.ItemDescription);
                        break;
                    case AssignedAssetListFields.AssetCategory:
                        data = data.OrderBy(order => order.AssetCategory);
                        break;
                    case AssignedAssetListFields.DepartmentName:
                        data = data.OrderBy(order => order.DepartmentName);
                        break;
                    case AssignedAssetListFields.AssignmentTypeName:
                        data = data.OrderBy(order => order.AssignmentTypeName);
                        break;
                    case AssignedAssetListFields.AssignedTo:
                        data = data.OrderBy(order => order.AssignedTo);
                        break;
                    case AssignedAssetListFields.AssignedQty:
                        data = data.OrderBy(order => order.AssignedQty);
                        break;
                    case AssignedAssetListFields.CurrentAdmin:
                        data = data.OrderBy(order => order.CurrentAdmin);
                        break;
                    case AssignedAssetListFields.IsBillableAsset:
                        data = data.OrderBy(order => order.IsBillableAsset);
                        break;
                    case AssignedAssetListFields.ReceiveDate:
                        data = data.OrderBy(order => order.ReceiveDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssignedAssetListFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case AssignedAssetListFields.ItemDescription:
                        data = data.OrderByDescending(order => order.ItemDescription);
                        break;
                    case AssignedAssetListFields.AssetCategory:
                        data = data.OrderByDescending(order => order.AssetCategory);
                        break;
                    case AssignedAssetListFields.DepartmentName:
                        data = data.OrderByDescending(order => order.DepartmentName);
                        break;
                    case AssignedAssetListFields.AssignmentTypeName:
                        data = data.OrderByDescending(order => order.AssignmentTypeName);
                        break;
                    case AssignedAssetListFields.AssignedTo:
                        data = data.OrderByDescending(order => order.AssignedTo);
                        break;
                    case AssignedAssetListFields.AssignedQty:
                        data = data.OrderByDescending(order => order.AssignedQty);
                        break;
                    case AssignedAssetListFields.CurrentAdmin:
                        data = data.OrderByDescending(order => order.CurrentAdmin);
                        break;
                    case AssignedAssetListFields.IsBillableAsset:
                        data = data.OrderByDescending(order => order.IsBillableAsset);
                        break;
                    case AssignedAssetListFields.ReceiveDate:
                        data = data.OrderByDescending(order => order.ReceiveDate);
                        break;
                }
            }
            return data;
        }

        private static AssignedAssetListFields GetFieldEnum(string FieldValue)
        {
            return (AssignedAssetListFields)Enum.Parse(typeof(AssignedAssetListFields), FieldValue);
        }
    }
}
