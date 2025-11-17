using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PriceSheetMasterViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public long CategoryId { get; set; }
        public List<long> CategoryIds { get; set; }
        public string CategoryName { get; set; }

        public long ItemCodeId { get; set; }

        public long JobTicketCategoryId { get; set; }

        public string JobTicketCategoryName { get; set; }

        public List<CategorySelectListItem> ListOfItemCategory { get; set; }

        public List<SelectListItem> ListOfJobTicketCategoryName { get; set; }

        public PriceSheetMasterViewModel()
        {
            ListOfItemCategory = new List<CategorySelectListItem>();
            ListOfJobTicketCategoryName = new List<SelectListItem>();
            CategoryIds = new List<long>();
        }

    }

    public class PriceSheetMasterViewModelData
    {
        public List<PriceSheetMasterViewModel> Data { get; set; }
        public int Total { get; set; }
    }


}
