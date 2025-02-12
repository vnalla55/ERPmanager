using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AssetCategoryByItemCodeViewModel
    {
        public string ItemClass { get; set; }
        public long ItemClassId { get; set; }
        public string ItemCategory { get; set; }
        public long ItemCategoryId { get; set; }
        public List<SelectListItem> ListOfItemCode { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }
        public AssetCategoryByItemCodeViewModel()
        {
            ListOfItemCode = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
        }
    }
}
