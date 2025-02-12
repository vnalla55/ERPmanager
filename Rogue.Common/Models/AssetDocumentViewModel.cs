using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AssetDocumentViewModel : BaseViewModel
    {
        public Guid DocumentId { get; set; }

        public Guid AssignAssetId { get; set; }

        public string Description { get; set; }

        public Nullable<Guid> DocumentTypeId { get; set; }

        public string FileName { get; set; }   //For Sysytem Generated File Name 

        public string FileExtension { get; set; }

        public string DisplayName { get; set; }  //For Displaying File Name

        public DateTime StartDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public string AddedByName { get; set; }

        public IFormFile File { get; set; }

        public string FullFilePath { get; set; }

        public List<SelectListItem> ListOfDocumentType { get; set; }

        public string DocumentTypeName { get; set; }

        public AssetDocumentViewModel()
        {
            ListOfDocumentType = new List<SelectListItem>();
        }
    }

    public class AssetDocumentViewModelData
    {
        public List<AssetDocumentViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
