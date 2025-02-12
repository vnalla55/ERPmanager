using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ProjectJobItemsViewModel
    {
        public Guid Id { get; set; } //ProjectBidItemDetailId

        public Guid ProjectId { get; set; } //for Saving

        public Guid TemplateProjectId { get; set; } //For Loading Template

        public Guid BidClassId { get; set; }

        public Guid BidItemId { get; set; }

        public int BidItemQty { get; set; }
        public decimal NetProfitMargin { get; set; }
        public decimal NetProfitMarkup { get; set; }
        public long CustomerId { get; set; }
        public List<ProjectEmployeeDetailViewModel> ProjectEmployees { get; set; }
        public List<ProjectContractEmployeeDetailViewModel> ProjectContractEmployees { get; set; }
        public List<ProjectFleetDetailViewModel> ProjectFleets { get; set; }
        public List<ProjectEquipmentDetailViewModel> ProjectEquipments { get; set; }
        public List<ProjectHaulDetailViewModel> ProjectHauls { get; set; }
        public List<ProjectServiceDetailViewModel> ProjectServices { get; set; }
        public List<ProjectMaterialDetailViewModel> ProjectMaterials { get; set; }
        public List<ProjectAssetDetailViewModel> ProjectFleetAssets { get; set; }
        public List<ProjectAssetDetailViewModel> ProjectEquipmentAssets { get; set; }
        public List<ProjectAssetDetailViewModel> ProjectHaulAssets { get; set; }
        public List<ProjectAssetDetailViewModel> ProjectServiceAssets { get; set; }
        public List<ProjectAssetDetailViewModel> ProjectMaterialAssets { get; set; }

        public decimal ProfitMargin { get; set; }
        public decimal TaxRate { get; set; }
        public decimal OverheadRate { get; set; }
        public decimal BondRate { get; set; }

        public string SaveAsTemplate { get; set; }

        public Guid TemplateId { get; set; }

        public List<SelectListItem> ListOfTemplate { get; set; }

        public List<SelectListItem> ListOfSaveAsTemplate { get; set; }

        public List<SelectListItem> ListOfBidClass { get; set; }

        public List<SelectListItem> ListOfBidItem { get; set; }

        public string TemplateName { get; set; }

        public Guid UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public bool IsRateFromMarkup { get; set; }
        //public Nullable<int> CustomerSalesTaxTypeId { get; set; }
        //public Nullable<Guid> CustomTaxRatesId { get; set; }
        //public List<SelectListItem> ListOfCustomTaxRates { get; set; }
        public decimal TaxPercentage { get; set; }
        public string TaxApplicable { get; set; }
        public string RedirectLocation { get; set; }
        public ProjectJobItemsViewModel()
        {
            ProjectEmployees = new List<ProjectEmployeeDetailViewModel>();
            ProjectContractEmployees = new List<ProjectContractEmployeeDetailViewModel>();
            ProjectFleets = new List<ProjectFleetDetailViewModel>();
            ProjectEquipments = new List<ProjectEquipmentDetailViewModel>();
            ProjectHauls = new List<ProjectHaulDetailViewModel>();
            ProjectServices = new List<ProjectServiceDetailViewModel>();
            ProjectMaterials = new List<ProjectMaterialDetailViewModel>();
            ProjectFleetAssets = new List<ProjectAssetDetailViewModel>();
            ProjectEquipmentAssets = new List<ProjectAssetDetailViewModel>();
            ProjectHaulAssets = new List<ProjectAssetDetailViewModel>();
            ProjectServiceAssets = new List<ProjectAssetDetailViewModel>();
            ProjectMaterialAssets = new List<ProjectAssetDetailViewModel>();

            ListOfTemplate = new List<SelectListItem>();
            ListOfSaveAsTemplate = new List<SelectListItem>();
            ListOfBidClass = new List<SelectListItem>();
            ListOfBidItem = new List<SelectListItem>();
            //ListOfCustomTaxRates = new List<SelectListItem>();
        }


    }
}
