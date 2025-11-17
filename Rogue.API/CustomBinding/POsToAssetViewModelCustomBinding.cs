using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class POsToAssetViewModelCustomBinding
    {
        public enum POsToAssetViewModelFields
        {
            TransactionBranch,
            PurchaseOrderNo,
            LeaseLocationName,
            TranscationType,
            ItemDescription,
            AssetType,
            UnitOfMeasureName,
            OriginalQuantity,
            OpenQuantity,
            OpenAmount,
            OriginalAmount
        }

        public static IQueryable<POsToAssetViewModel> ApplyFiltering(this IQueryable<POsToAssetViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<POsToAssetViewModel> ApplyFilter(IQueryable<POsToAssetViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            POsToAssetViewModelFields FilterEnum = (POsToAssetViewModelFields)Enum.Parse(typeof(POsToAssetViewModelFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case POsToAssetViewModelFields.TransactionBranch:
                    string transactionBranch = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TransactionBranch) && o.TransactionBranch.Contains(transactionBranch));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TransactionBranch) && !o.TransactionBranch.Contains(transactionBranch));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TransactionBranch) && Equals(o.TransactionBranch, transactionBranch) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TransactionBranch) && Equals(o.TransactionBranch, transactionBranch) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TransactionBranch) && o.TransactionBranch.StartsWith(transactionBranch) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TransactionBranch) && o.TransactionBranch.EndsWith(transactionBranch) == true);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.PurchaseOrderNo:
                    string purchaseOrderNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && !o.PurchaseOrderNo.Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, purchaseOrderNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.StartsWith(purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.EndsWith(purchaseOrderNo) == true);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.LeaseLocationName:
                    string leaseLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && !o.LeaseLocationName.Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.StartsWith(leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.EndsWith(leaseLocationName) == true);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.TranscationType:
                    string transcationType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TranscationType) && o.TranscationType.Contains(transcationType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TranscationType) && !o.TranscationType.Contains(transcationType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TranscationType) && Equals(o.TranscationType, transcationType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TranscationType) && Equals(o.TranscationType, transcationType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TranscationType) && o.TranscationType.StartsWith(transcationType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TranscationType) && o.TranscationType.EndsWith(transcationType) == true);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.ItemDescription:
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
                case POsToAssetViewModelFields.AssetType:
                    string assetType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetType) && o.AssetType.Contains(assetType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetType) && !o.AssetType.Contains(assetType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetType) && Equals(o.AssetType, assetType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetType) && Equals(o.AssetType, assetType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetType) && o.AssetType.StartsWith(assetType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetType) && o.AssetType.EndsWith(assetType) == true);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.UnitOfMeasureName:
                    string unitOfMeasureName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.Contains(unitOfMeasureName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && !o.UnitOfMeasureName.Contains(unitOfMeasureName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && Equals(o.UnitOfMeasureName, unitOfMeasureName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && Equals(o.UnitOfMeasureName, unitOfMeasureName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.StartsWith(unitOfMeasureName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UnitOfMeasureName) && o.UnitOfMeasureName.EndsWith(unitOfMeasureName) == true);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.OriginalQuantity:
                    decimal originalQuantity = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OriginalQuantity == originalQuantity);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OriginalQuantity > originalQuantity);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OriginalQuantity >= originalQuantity);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OriginalQuantity < originalQuantity);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OriginalQuantity <= originalQuantity);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OriginalQuantity != originalQuantity);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.OpenQuantity:
                    decimal openQuantity = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OpenQuantity == openQuantity);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OpenQuantity > openQuantity);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OpenQuantity >= openQuantity);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OpenQuantity < openQuantity);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OpenQuantity <= openQuantity);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OpenQuantity != openQuantity);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.OpenAmount:
                    decimal openAmount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OpenAmount == openAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OpenAmount > openAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OpenAmount >= openAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OpenAmount < openAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OpenAmount <= openAmount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OpenAmount != openAmount);
                            break;
                    }
                    break;
                case POsToAssetViewModelFields.OriginalAmount:
                    decimal originalAmount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OriginalAmount == originalAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OriginalAmount > originalAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OriginalAmount >= originalAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OriginalAmount < originalAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OriginalAmount <= originalAmount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OriginalAmount != originalAmount);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<POsToAssetViewModel> ApplyPaging(this IQueryable<POsToAssetViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<POsToAssetViewModel> ApplySorting(this IQueryable<POsToAssetViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<POsToAssetViewModel> AddSortExpression(IQueryable<POsToAssetViewModel> data, int sortDirection, string memberName)
        {
            POsToAssetViewModelFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case POsToAssetViewModelFields.TransactionBranch:
                        data = data.OrderBy(order => order.TransactionBranch);
                        break;
                    case POsToAssetViewModelFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case POsToAssetViewModelFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case POsToAssetViewModelFields.TranscationType:
                        data = data.OrderBy(order => order.TranscationType);
                        break;
                    case POsToAssetViewModelFields.ItemDescription:
                        data = data.OrderBy(order => order.ItemDescription);
                        break;
                    case POsToAssetViewModelFields.UnitOfMeasureName:
                        data = data.OrderBy(order => order.UnitOfMeasureName);
                        break;
                    case POsToAssetViewModelFields.AssetType:
                        data = data.OrderBy(order => order.AssetType);
                        break;
                    case POsToAssetViewModelFields.OriginalQuantity:
                        data = data.OrderBy(order => order.OriginalQuantity);
                        break;
                    case POsToAssetViewModelFields.OpenQuantity:
                        data = data.OrderBy(order => order.OpenQuantity);
                        break;
                    case POsToAssetViewModelFields.OpenAmount:
                        data = data.OrderBy(order => order.OpenAmount);
                        break;
                    case POsToAssetViewModelFields.OriginalAmount:
                        data = data.OrderBy(order => order.OriginalAmount);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case POsToAssetViewModelFields.TransactionBranch:
                        data = data.OrderByDescending(order => order.TransactionBranch);
                        break;
                    case POsToAssetViewModelFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case POsToAssetViewModelFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case POsToAssetViewModelFields.TranscationType:
                        data = data.OrderByDescending(order => order.TranscationType);
                        break;
                    case POsToAssetViewModelFields.ItemDescription:
                        data = data.OrderByDescending(order => order.ItemDescription);
                        break;
                    case POsToAssetViewModelFields.UnitOfMeasureName:
                        data = data.OrderByDescending(order => order.UnitOfMeasureName);
                        break;
                    case POsToAssetViewModelFields.AssetType:
                        data = data.OrderByDescending(order => order.AssetType);
                        break;
                    case POsToAssetViewModelFields.OriginalQuantity:
                        data = data.OrderByDescending(order => order.OriginalQuantity);
                        break;
                    case POsToAssetViewModelFields.OpenQuantity:
                        data = data.OrderByDescending(order => order.OpenQuantity);
                        break;
                    case POsToAssetViewModelFields.OpenAmount:
                        data = data.OrderByDescending(order => order.OpenAmount);
                        break;
                    case POsToAssetViewModelFields.OriginalAmount:
                        data = data.OrderByDescending(order => order.OriginalAmount);
                        break;
                }
            }
            return data;
        }

        private static POsToAssetViewModelFields GetFieldEnum(string FieldValue)
        {
            return (POsToAssetViewModelFields)Enum.Parse(typeof(POsToAssetViewModelFields), FieldValue);
        }
    }
}
