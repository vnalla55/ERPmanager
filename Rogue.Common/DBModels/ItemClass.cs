using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ItemClass
    {
        [Key]
        public long ItemClassId { get; set; }

        public string ItemClassName { get; set; }

        //public Nullable<long> ItemCategoryId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

        public string SystemUseNo { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }

        public string QuickBookId { get; set; }
        public string SyncToken { get; set; }

        public string BillComId { get; set; }
    }
}
