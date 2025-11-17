using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class FillPurchaseOrderNo
    {
        public List<SelectListItem> ListOfPurchaseOrderNo { get; set; }

        public List<SelectListItemCustome> ListOfFleetPurchaseOrder { get; set; }
        public List<SelectListItemCustome> ListOfEquipmentTypePurchaseOrder { get; set; }

        public List<SelectListItemCustome> ListOfHaulPurchaseOrder { get; set; }

        public List<SelectListItemCustome> ListOfServicePurchaseOrder { get; set; }

        public List<SelectListItemCustome> ListOfMaterialPurchaseOrder { get; set; }

        public List<SelectListItem> ListOfRateType { get; set; }

        public FillPurchaseOrderNo()
        {
            ListOfPurchaseOrderNo = new List<SelectListItem>();
            ListOfEquipmentTypePurchaseOrder = new List<SelectListItemCustome>();
            ListOfHaulPurchaseOrder = new List<SelectListItemCustome>();
            ListOfServicePurchaseOrder = new List<SelectListItemCustome>();
            ListOfMaterialPurchaseOrder = new List<SelectListItemCustome>();
            ListOfRateType = new List<SelectListItem>();

        }
    }


    public class SelectListItemCustome
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public bool IsAsset { get; set; }
        public string ItemDescription { get; set; }
    }

    public class AllPurchaseOrderNo
    {
        public string Text { get; set; }

        public string Value { get; set; }

        public long ItemCategoryId { get; set; }

        public string Name { get; set; }
        public string POName { get; set; }
        public long PORecurringTypeId { get; set; }
        public string POId { get; set; }
        public string ItemName { get; set; }
        public string ItemCodeId { get; set; }
        public decimal Quantity { get; set; }
        public decimal ReceiveQuantity { get; set; }
        //public long ItemClassId { get; set; }

        public string MeasureTypeName { get; set; }
        public Guid MeasureTypeId { get; set; }

    }
}
