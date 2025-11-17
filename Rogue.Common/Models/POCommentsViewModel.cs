using System;

namespace Rogue.Common.Models
{
    public class POCommentsViewModel
    {
        public Guid Id { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public string Comments { get; set; }

        public string CommentedBy { get; set; }

        public DateTime CommentDate { get; set; }

        public bool IsCommentFromAdminPanel { get; set; }
    }

    public class AddPOCommentRequestViewModel
    {
        public Guid PurchaseOrderId { get; set; }
        public string Comments { get; set; }
        public int UserType { get; set; }
    }

}
