using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class AssignAssetsViewModel : BaseViewModel
    {
        public Guid AssignAssetId { get; set; }
        public Nullable<Guid> PurchaseOrderId { get; set; }

        public Nullable<long> PurchaseOrderDetailId { get; set; }

        public Guid ItemCodeId { get; set; }

        public string ItemDescription { get; set; }
        public string ItemName { get; set; }
        public string ItemClassName { get; set; }
        public Nullable<long> ItemClassId { get; set; }
        public DateTime ReceivedDate { get; set; }

        public string Make { get; set; }

        public string Model { get; set; }

        public DateTime PlacedInServiceDate { get; set; }

        public Nullable<Guid> AssetClassId { get; set; }

        public Nullable<Guid> AssignmentTypeId { get; set; }

        public string BillableAsset { get; set; }

        public decimal Cost { get; set; }

        public string PurchasedFrom { get; set; }

        public string SerialNoOrVin { get; set; }

        public string Warranty { get; set; }

        public Nullable<Guid> DepartmentId { get; set; }

        public Nullable<Guid> AssignTo { get; set; }

        public int SelectedItemCount { get; set; }

        public Nullable<Guid> AssetCategoryId { get; set; }

        public Nullable<long> BranchLocationId { get; set; }
        public bool IsAssetLocation { get; set; }

        public Nullable<Guid> AssetLocationId { get; set; }

        public string AssignAssetNo { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; } = string.Empty;

        public Nullable<DateTime> PurchaseDate { get; set; }

        public List<SelectListItem> ListOfDepartment { get; set; }

        public List<SelectListItem> ListOfAssignmentType { get; set; }

        public List<SelectListItem> ListOfSupervisor { get; set; }

        public List<SelectListItem> ListOfBillableAsset { get; set; }

        public List<SelectListItem> ListOfAssetCategory { get; set; }

        public List<SelectListItem> ListOfAssetLocation { get; set; }

        public List<SelectListItem> ListOfBranchLocation { get; set; }

        public List<SelectListItem> ListOfItemCode { get; set; } //For New Asset Add/Edit Only

        public bool IsFromNewAsset { get; set; } //For New Asset  

        public AssetPhotosViewModel AssetPhotosViewModel { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }

        public AssignAssetsViewModel()
        {
            ListOfDepartment = new List<SelectListItem>();
            ListOfAssignmentType = new List<SelectListItem>();
            ListOfSupervisor = new List<SelectListItem>();
            ListOfBillableAsset = new List<SelectListItem>();
            ListOfAssetCategory = new List<SelectListItem>();
            ListOfAssetLocation = new List<SelectListItem>();
            ListOfBranchLocation = new List<SelectListItem>();
            ListOfItemCode = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            AssetPhotosViewModel = new AssetPhotosViewModel();
        }
    }

    #region Merge Asset
    public class SaveMergeAssetViewModel
    {
        [Required(ErrorMessage = "AssignAssetId field is required.")]
        public Guid AssignAssetId { get; set; }

        [Required(ErrorMessage = "AssignAssetIdMergeWith field is required.")]
        public Guid AssignAssetIdMergeWith { get; set; }

        [Required(ErrorMessage = "IsWantToMergeWithParent field is required.")]
        public bool IsWantToMergeWithParent { get; set; } //1- For Parent, 0-Child
        public bool IsTransactAsAwhole { get; set; }
        public Guid MergedBy { get; set; }
    }
    public class MergeAssetViewModel
    {
        public Guid AssignAssetId { get; set; }
        public string AssetName { get; set; }
        public string Relation { get; set; }
        public string AssignAssetNo { get; set; }
        public string Description { get; set; }
        public bool IsCurrentRecord { get; set; }

        public List<SelectListItem> ListOfAssignAssetNo { get; set; }

        public MergeAssetViewModel()
        {
            ListOfAssignAssetNo = new List<SelectListItem>();
        }
    }

    public class MergeAssetViewModelData
    {
        public List<MergeAssetViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class UpdateTransactAsAWholeViewModel
    {
        [Required(ErrorMessage = "AssignAssetId field is required.")]
        public Guid AssignAssetId { get; set; }
        [Required(ErrorMessage = "IsTransactAsAwhole field is required.")]
        public bool IsTransactAsAwhole { get; set; }
    }

    public class UnlinkAssetViewModel
    {
        public Guid AssignAssetId { get; set; }
        public Guid EditAssignAssetId { get; set; }
    }

    public class AssignAssetItemDetailViewModel
    {
        public string ItemDescription { get; set; }
        public string ItemName { get; set; }

        public string ItemClassName { get; set; }

        public decimal Cost { get; set; }

        public long ItemCategoryId { get; set; }

        public long ItemClassId { get; set; }
    }
    #endregion
}
