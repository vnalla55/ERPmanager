using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AssetPhotosViewModel : BaseViewModel
    {
        public Guid AssignAssetId { get; set; }

        public List<AssetPhotoInfo> AssetPhotoInfos { get; set; }

        public AssetPhotosViewModel()
        {
            AssetPhotoInfos = new List<AssetPhotoInfo>();
        }
    }

    public class AssetPhotoInfo
    {
        public Guid AssetPhotoId { get; set; } // Id - Primary Key

        public IFormFile AssetPhotos { get; set; }

        public string DisplayName { get; set; }

        public string FileName { get; set; }

        public string FullPath { get; set; }
    }
}
