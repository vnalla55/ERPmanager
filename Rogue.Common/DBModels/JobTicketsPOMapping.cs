using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobTicketsPOMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        //public Nullable<long> ItemClassId { get; set; }

        //public Nullable<long> ItemCategoryId { get; set; }

    }
}
