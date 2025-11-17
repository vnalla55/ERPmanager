using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BulkCategoryAssignmentViewModel : BaseViewModel
    {
        public List<Guid> ItemCodeIds { get; set; }
        public long JobTicketCategoryId { get; set; }

        public BulkCategoryAssignmentViewModel()
        {
            ItemCodeIds = new List<Guid>();
        }
    }

    public class UncategorizedItemViewModel
    {
        public Guid ItemCodeId { get; set; }
        public string ItemCodeName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemClassName { get; set; }
        public string ItemCategoryName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class UncategorizedItemsData
    {
        public List<UncategorizedItemViewModel> Data { get; set; }
        public int Total { get; set; }

        public UncategorizedItemsData()
        {
            Data = new List<UncategorizedItemViewModel>();
        }
    }
}