using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.AssetLocationCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class ManageAssetListCustomBinding
    {
        public enum ManageAssetFields
        {
            AssetId,
            ItemDescription,
            Brand,
            PurchaseDate,
            AssignedQty,
            Cost,
            PurchasedFrom,
            Model,
            SerialOrVin,
            BranchLocationName,
            AssetLocationName,
            AssetCategoryName,
            DepartmentName,
            AssignedToName,
            Status,
            EventName,
            Relation,
            LeasedTo,
            CustomerLocationName,
            Notes,
            CreatedByName,
            CheckOutDate,
            DueDate,
            CreatedDate,
            ApprovedStatus,

        }

        public static IQueryable<ManageAssetListViewModel> ApplyFiltering(this IQueryable<ManageAssetListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ManageAssetListViewModel> ApplyFilter(IQueryable<ManageAssetListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ManageAssetFields FilterEnum = (ManageAssetFields)Enum.Parse(typeof(ManageAssetFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ManageAssetFields.AssetId:
                    string assetId = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetId) && o.AssetId.Contains(assetId));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetId) && !o.AssetId.Contains(assetId));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetId) && Equals(o.AssetId, assetId) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetId) && Equals(o.AssetId, assetId) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetId) && o.AssetId.StartsWith(assetId) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetId) && o.AssetId.EndsWith(assetId) == true);
                            break;
                    }
                    break;
                case ManageAssetFields.ItemDescription:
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
                case ManageAssetFields.Brand:
                    string brand = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Brand) && o.Brand.Contains(brand));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Brand) && !o.Brand.Contains(brand));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Brand) && Equals(o.Brand, brand) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Brand) && Equals(o.Brand, brand) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Brand) && o.Brand.StartsWith(brand) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Brand) && o.Brand.EndsWith(brand) == true);
                            break;
                    }
                    break;
                case ManageAssetFields.PurchasedFrom:
                    string purchasedFrom = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchasedFrom) && o.PurchasedFrom.Contains(purchasedFrom));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchasedFrom) && !o.PurchasedFrom.Contains(purchasedFrom));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchasedFrom) && Equals(o.PurchasedFrom, purchasedFrom) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchasedFrom) && Equals(o.PurchasedFrom, purchasedFrom) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchasedFrom) && o.PurchasedFrom.StartsWith(purchasedFrom) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchasedFrom) && o.PurchasedFrom.EndsWith(purchasedFrom) == true);
                            break;
                    }
                    break;
                case ManageAssetFields.Model:
                    string model = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && o.Model.Contains(model));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && !o.Model.Contains(model));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && Equals(o.Model, model) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && Equals(o.Model, model) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && o.Model.StartsWith(model) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Model) && o.Model.EndsWith(model) == true);
                            break;
                    }
                    break;
                case ManageAssetFields.SerialOrVin:
                    string serialOrVin = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SerialOrVin) && o.SerialOrVin.Contains(serialOrVin));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SerialOrVin) && !o.SerialOrVin.Contains(serialOrVin));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SerialOrVin) && Equals(o.SerialOrVin, serialOrVin) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SerialOrVin) && Equals(o.SerialOrVin, serialOrVin) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SerialOrVin) && o.SerialOrVin.StartsWith(serialOrVin) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SerialOrVin) && o.SerialOrVin.EndsWith(serialOrVin) == true);
                            break;
                    }
                    break;
                case ManageAssetFields.BranchLocationName:
                    string branchLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.Contains(branchLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.Contains(branchLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.StartsWith(branchLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.EndsWith(branchLocationName) == true);
                            break;
                    }
                    break;
                case ManageAssetFields.AssetLocationName:
                    string assetLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.Contains(assetLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && !o.AssetLocationName.Contains(assetLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && Equals(o.AssetLocationName, assetLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && Equals(o.AssetLocationName, assetLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.StartsWith(assetLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetLocationName) && o.AssetLocationName.EndsWith(assetLocationName) == true);
                            break;
                    }
                    break;
                case ManageAssetFields.AssetCategoryName:
                    string assetCategoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && o.AssetCategoryName.Contains(assetCategoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && !o.AssetCategoryName.Contains(assetCategoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && Equals(o.AssetCategoryName, assetCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && Equals(o.AssetCategoryName, assetCategoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && o.AssetCategoryName.StartsWith(assetCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssetCategoryName) && o.AssetCategoryName.EndsWith(assetCategoryName) == true);
                            break;
                    }
                    break;
                case ManageAssetFields.DepartmentName:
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
                            source = source.Where(o => (!string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, departmentName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.StartsWith(departmentName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.EndsWith(departmentName) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.AssignedToName:
                    string assignedToName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedToName) && o.AssignedToName.Contains(assignedToName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignedToName) && !o.AssignedToName.Contains(assignedToName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.AssignedToName) && Equals(o.AssignedToName, assignedToName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.AssignedToName) && Equals(o.AssignedToName, assignedToName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.AssignedToName) && o.AssignedToName.StartsWith(assignedToName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.AssignedToName) && o.AssignedToName.EndsWith(assignedToName) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.Status:
                    string status = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.Contains(status));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && !o.Status.Contains(status));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Status) && Equals(o.Status, status) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Status) && Equals(o.Status, status) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Status) && o.Status.StartsWith(status) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Status) && o.Status.EndsWith(status) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.EventName:
                    string eventName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EventName) && o.EventName.Contains(eventName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EventName) && !o.EventName.Contains(eventName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.EventName) && Equals(o.EventName, eventName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.EventName) && Equals(o.EventName, eventName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.EventName) && o.EventName.StartsWith(eventName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.EventName) && o.EventName.EndsWith(eventName) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.Relation:
                    string relation = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Relation) && o.Relation.Contains(relation));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Relation) && !o.Relation.Contains(relation));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Relation) && Equals(o.Relation, relation) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Relation) && Equals(o.Relation, relation) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Relation) && o.Relation.StartsWith(relation) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Relation) && o.Relation.EndsWith(relation) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.LeasedTo:
                    string leasedTo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeasedTo) && o.LeasedTo.Contains(leasedTo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeasedTo) && !o.LeasedTo.Contains(leasedTo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.LeasedTo) && Equals(o.LeasedTo, leasedTo) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.LeasedTo) && Equals(o.LeasedTo, leasedTo) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.LeasedTo) && o.LeasedTo.StartsWith(leasedTo) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.LeasedTo) && o.LeasedTo.EndsWith(leasedTo) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.CustomerLocationName:
                    string customerLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerLocationName) && o.CustomerLocationName.Contains(customerLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerLocationName) && !o.CustomerLocationName.Contains(customerLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerLocationName) && Equals(o.CustomerLocationName, customerLocationName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerLocationName) && Equals(o.CustomerLocationName, customerLocationName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerLocationName) && o.CustomerLocationName.StartsWith(customerLocationName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerLocationName) && o.CustomerLocationName.EndsWith(customerLocationName) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.Notes:
                    string notes = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Notes) && o.Notes.Contains(notes));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Notes) && !o.Notes.Contains(notes));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Notes) && Equals(o.Notes, notes) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Notes) && Equals(o.Notes, notes) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Notes) && o.Notes.StartsWith(notes) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.Notes) && o.Notes.EndsWith(notes) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.CreatedByName:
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
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName, createdByName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CreatedByName) && Equals(o.CreatedByName, createdByName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.StartsWith(createdByName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.EndsWith(createdByName) == true));
                            break;
                    }
                    break;
                case ManageAssetFields.CheckOutDate:
                    DateTime Date = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.CheckOutDate.HasValue && Equals(o.CheckOutDate.Value.Date, Date.Date) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.CheckOutDate.HasValue && Equals(o.CheckOutDate.Value.Date, Date.Date) == false));
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => (o.CheckOutDate.HasValue && o.CheckOutDate.Value.Date > Date.Date));
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => (o.CheckOutDate.HasValue && o.CheckOutDate.Value.Date >= Date.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => (o.CheckOutDate.HasValue && o.CheckOutDate.Value.Date < Date.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => (o.CheckOutDate.HasValue && o.CheckOutDate.Value.Date <= Date.Date));
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.CheckOutDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CheckOutDate.HasValue);
                            break;
                    }
                    break;
                case ManageAssetFields.DueDate:
                    DateTime DueDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, DueDate.Date) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, DueDate.Date) == false));
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date > DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date >= DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date < DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && o.DueDate.Value.Date <= DueDate.Date));
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.DueDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate.HasValue);
                            break;
                    }
                    break;
                case ManageAssetFields.PurchaseDate:
                    DateTime purchaseDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.PurchaseDate.Date, purchaseDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.PurchaseDate.Date, purchaseDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.PurchaseDate.Date > purchaseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.PurchaseDate.Date >= purchaseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.PurchaseDate.Date < purchaseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.PurchaseDate.Date <= purchaseDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.PurchaseDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.PurchaseDate != null);
                            break;
                    }
                    break;
                case ManageAssetFields.CreatedDate:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CreatedDate.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CreatedDate.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CreatedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CreatedDate != null);
                            break;
                    }
                    break;
                case ManageAssetFields.Cost:
                    decimal cost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Cost == cost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Cost > cost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Cost >= cost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Cost < cost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Cost <= cost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Cost != cost);
                            break;
                    }
                    break;
                case ManageAssetFields.ApprovedStatus:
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
            }
            return source;
        }

        public static IQueryable<ManageAssetListViewModel> ApplyPaging(this IQueryable<ManageAssetListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ManageAssetListViewModel> ApplySorting(this IQueryable<ManageAssetListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ManageAssetListViewModel> AddSortExpression(IQueryable<ManageAssetListViewModel> data, int sortDirection, string memberName)
        {
            ManageAssetFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ManageAssetFields.AssetId:
                        data = data.OrderBy(order => order.AssetId);
                        break;
                    case ManageAssetFields.ItemDescription:
                        data = data.OrderBy(order => order.ItemDescription);
                        break;
                    case ManageAssetFields.Brand:
                        data = data.OrderBy(order => order.Brand);
                        break;
                    case ManageAssetFields.PurchasedFrom:
                        data = data.OrderBy(order => order.PurchasedFrom);
                        break;
                    case ManageAssetFields.Model:
                        data = data.OrderBy(order => order.Model);
                        break;
                    case ManageAssetFields.SerialOrVin:
                        data = data.OrderBy(order => order.SerialOrVin);
                        break;
                    case ManageAssetFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                    case ManageAssetFields.AssetLocationName:
                        data = data.OrderBy(order => order.AssetLocationName);
                        break;
                    case ManageAssetFields.AssetCategoryName:
                        data = data.OrderBy(order => order.AssetCategoryName);
                        break;
                    case ManageAssetFields.DepartmentName:
                        data = data.OrderBy(order => order.DepartmentName);
                        break;
                    case ManageAssetFields.AssignedToName:
                        data = data.OrderBy(order => order.AssignedToName);
                        break;
                    case ManageAssetFields.Status:
                        data = data.OrderBy(order => order.Status);
                        break;
                    case ManageAssetFields.EventName:
                        data = data.OrderBy(order => order.EventName);
                        break;
                    case ManageAssetFields.Relation:
                        data = data.OrderBy(order => order.Relation);
                        break;
                    case ManageAssetFields.LeasedTo:
                        data = data.OrderBy(order => order.LeasedTo);
                        break;
                    case ManageAssetFields.CustomerLocationName:
                        data = data.OrderBy(order => order.CustomerLocationName);
                        break;
                    case ManageAssetFields.Notes:
                        data = data.OrderBy(order => order.Notes);
                        break;
                    case ManageAssetFields.CreatedByName:
                        data = data.OrderBy(order => order.CreatedByName);
                        break;
                    case ManageAssetFields.Cost:
                        data = data.OrderBy(order => order.Cost);
                        break;
                    case ManageAssetFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case ManageAssetFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    case ManageAssetFields.PurchaseDate:
                        data = data.OrderBy(order => order.PurchaseDate);
                        break;
                    case ManageAssetFields.CheckOutDate:
                        data = data.OrderBy(order => order.CheckOutDate);
                        break;
                    case ManageAssetFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ManageAssetFields.AssetId:
                        data = data.OrderByDescending(order => order.AssetId);
                        break;
                    case ManageAssetFields.ItemDescription:
                        data = data.OrderByDescending(order => order.ItemDescription);
                        break;
                    case ManageAssetFields.Brand:
                        data = data.OrderByDescending(order => order.Brand);
                        break;
                    case ManageAssetFields.PurchasedFrom:
                        data = data.OrderByDescending(order => order.PurchasedFrom);
                        break;
                    case ManageAssetFields.Model:
                        data = data.OrderByDescending(order => order.Model);
                        break;
                    case ManageAssetFields.SerialOrVin:
                        data = data.OrderByDescending(order => order.SerialOrVin);
                        break;
                    case ManageAssetFields.BranchLocationName:
                        data = data.OrderByDescending(order => order.BranchLocationName);
                        break;
                    case ManageAssetFields.AssetLocationName:
                        data = data.OrderByDescending(order => order.AssetLocationName);
                        break;
                    case ManageAssetFields.AssetCategoryName:
                        data = data.OrderByDescending(order => order.AssetCategoryName);
                        break;
                    case ManageAssetFields.DepartmentName:
                        data = data.OrderByDescending(order => order.DepartmentName);
                        break;
                    case ManageAssetFields.AssignedToName:
                        data = data.OrderByDescending(order => order.AssignedToName);
                        break;
                    case ManageAssetFields.Status:
                        data = data.OrderByDescending(order => order.Status);
                        break;
                    case ManageAssetFields.EventName:
                        data = data.OrderByDescending(order => order.EventName);
                        break;
                    case ManageAssetFields.Relation:
                        data = data.OrderByDescending(order => order.Relation);
                        break;
                    case ManageAssetFields.LeasedTo:
                        data = data.OrderByDescending(order => order.LeasedTo);
                        break;
                    case ManageAssetFields.CustomerLocationName:
                        data = data.OrderByDescending(order => order.CustomerLocationName);
                        break;
                    case ManageAssetFields.Notes:
                        data = data.OrderByDescending(order => order.Notes);
                        break;
                    case ManageAssetFields.CreatedByName:
                        data = data.OrderByDescending(order => order.CreatedByName);
                        break;
                    case ManageAssetFields.Cost:
                        data = data.OrderByDescending(order => order.Cost);
                        break;
                    case ManageAssetFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case ManageAssetFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    case ManageAssetFields.PurchaseDate:
                        data = data.OrderByDescending(order => order.PurchaseDate);
                        break;
                    case ManageAssetFields.CheckOutDate:
                        data = data.OrderByDescending(order => order.CheckOutDate);
                        break;
                    case ManageAssetFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                }
            }
            return data;
        }

        private static ManageAssetFields GetFieldEnum(string FieldValue)
        {
            return (ManageAssetFields)Enum.Parse(typeof(ManageAssetFields), FieldValue);
        }
    }

}
