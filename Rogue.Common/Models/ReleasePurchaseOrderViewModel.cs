using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ReleasePurchaseOrderViewModel
    {
        public Guid PurchaseOrderId { get; set; }
        public Nullable<DateTime> ReleaseDate { get; set; }
        public Nullable<Guid> HauledById { get; set; }
        public Nullable<Guid> ReleaseGLCodeId { get; set; }
        public List<long> ItemListIds { get; set; }
        public List<SelectListItem> ListOfItems { get; set; }
        public List<SelectListItem> ListOfHauled { get; set; }
        public List<SelectListItem> ListOfGLCodes { get; set; }

        public ReleasePurchaseOrderViewModel()
        {
            ItemListIds = new List<long>();
            ListOfItems = new List<SelectListItem>();
            ListOfHauled = new List<SelectListItem>();
            ListOfGLCodes = new List<SelectListItem>();
        }
    }
}
