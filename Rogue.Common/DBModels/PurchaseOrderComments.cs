using System;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderComments
    {
        public Guid Id { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public string Comments { get; set; }
        public string CommentedBy { get; set; }
        public DateTime CommentDate { get; set; }
        public int UserType { get; set; }

    }
}
