using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ItemNameRowDto
    {
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public int ItemCodeCount { get; set; }
        public long? TicketCategoryId { get; set; }
        public string TicketCategoryName { get; set; }
        public List<string> CustomersPreview { get; set; }
        public int CustomersTotal { get; set; }
        public DateTime? LastUpdated { get; set; }
    }

    public class ItemCodeRowDto
    {
        public Guid ItemCodeId { get; set; }
        public string ItemCodeName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemCategoryName { get; set; }
        public string ItemClassName { get; set; }
        public string StatusName { get; set; }
    }

    public class AssignCategoryRequest
    {
        public long CategoryId { get; set; }
    }

    public class PagedResult<T>
    {
        public int Total { get; set; }
        public List<T> Data { get; set; }
    }
}


