using System;

namespace Rogue.Common.Models
{
    public class EditAssetHeaderDetailsViewModel
    {
        public Guid Id { get; set; } //AssignAssetId

        public string AssignAssetNo { get; set; } //AssetId/AssetTagId

        public string ItemCodeName { get; set; }

        public string PurchaseDate { get; set; }

        public decimal Cost { get; set; }

        public string Make { get; set; } //Brand

        public string Model { get; set; }

        public string PurchasedFrom { get; set; }

        public string SerialNoOrVin { get; set; }

        public string BranchLocationName { get; set; }

        public string AssetLocationName { get; set; }

        public string AssetCategoryName { get; set; }

        public string DepartmentName { get; set; }

        public string AssignedToName { get; set; }
        public string ItemDescription { get; set; }

        public int AssetEventAndStatusId { get; set; }

        public string Status { get; set; }

        public string EventName { get; set; }

        public AssetPhotosViewModel AssetPhotosViewModel { get; set; }

        public EditAssetHeaderDetailsViewModel()
        {
            AssetPhotosViewModel = new AssetPhotosViewModel();
        }
    }
}
