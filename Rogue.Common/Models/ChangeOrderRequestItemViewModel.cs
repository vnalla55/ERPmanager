using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ChangeOrderRequestItemViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid ChangeOrderId { get; set; }
        public string ChangeOrderNo { get; set; }
        public Guid BidClassId { get; set; }
        public Guid BidItemId { get; set; }
        public int BidItemQty { get; set; }
        public decimal NetProfitMargin { get; set; }
        public decimal NetProfitMarkup { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public Guid TemplateChangeOrderId { get; set; } //For Loading Template
        public long CustomerId { get; set; }
        public List<ChangeOrderEmployeeDetailViewModel> ChangeOrderEmployees { get; set; }
        public List<ChangeOrderFleetDetailViewModel> ChangeOrderFleets { get; set; }
        public List<ChangeOrderEquipmentDetailViewModel> ChangeOrderEquipments { get; set; }
        public List<ChangeOrderHaulDetailViewModel> ChangeOrderHauls { get; set; }
        public List<ChangeOrderServiceDetailViewModel> ChangeOrderServices { get; set; }
        public List<ChangeOrderMaterialDetailViewModel> ChangeOrderMaterials { get; set; }
        public List<ChangeOrderAssetDetailViewModel> ChangeOrderFleetAssets { get; set; }
        public List<ChangeOrderAssetDetailViewModel> ChangeOrderEquipmentAssets { get; set; }
        public List<ChangeOrderAssetDetailViewModel> ChangeOrderHaulAssets { get; set; }
        public List<ChangeOrderAssetDetailViewModel> ChangeOrderServiceAssets { get; set; }
        public List<ChangeOrderAssetDetailViewModel> ChangeOrderMaterialAssets { get; set; }

        public decimal ProfitMargin { get; set; }
        public decimal TaxRate { get; set; }
        public decimal OverheadRate { get; set; }
        public decimal BondRate { get; set; }

        public string SaveAsTemplate { get; set; }

        public Guid TemplateId { get; set; }

        public List<ProjectSelectList> ListOfProject { get; set; }
        public List<SelectListItem> ListOfTemplate { get; set; }

        public List<SelectListItem> ListOfSaveAsTemplate { get; set; }

        public List<SelectListItem> ListOfBidClass { get; set; }

        public List<SelectListItem> ListOfBidItem { get; set; }

        public string TemplateName { get; set; }

        public bool IsRateFromMarkup { get; set; }
        public Nullable<decimal> TaxPercentage { get; set; }
        public string TaxApplicable { get; set; }
        public string RedirectLocation { get; set; }
        public ChangeOrderRequestItemViewModel()
        {
            ChangeOrderEmployees = new List<ChangeOrderEmployeeDetailViewModel>();
            ChangeOrderFleets = new List<ChangeOrderFleetDetailViewModel>();
            ChangeOrderEquipments = new List<ChangeOrderEquipmentDetailViewModel>();
            ChangeOrderHauls = new List<ChangeOrderHaulDetailViewModel>();
            ChangeOrderServices = new List<ChangeOrderServiceDetailViewModel>();
            ChangeOrderMaterials = new List<ChangeOrderMaterialDetailViewModel>();
            ChangeOrderFleetAssets = new List<ChangeOrderAssetDetailViewModel>();
            ChangeOrderEquipmentAssets = new List<ChangeOrderAssetDetailViewModel>();
            ChangeOrderHaulAssets = new List<ChangeOrderAssetDetailViewModel>();
            ChangeOrderServiceAssets = new List<ChangeOrderAssetDetailViewModel>();
            ChangeOrderMaterialAssets = new List<ChangeOrderAssetDetailViewModel>();

            ListOfTemplate = new List<SelectListItem>();
            ListOfSaveAsTemplate = new List<SelectListItem>();
            ListOfBidClass = new List<SelectListItem>();
            ListOfBidItem = new List<SelectListItem>();
            ListOfProject = new List<ProjectSelectList>();
        }
    }
    public class ProjectSelectList
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public string CustomerId { get; set; }
    }
}
