using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class PurchaseOrderInvoiceComments
    {
        [Key]
        public Guid Id { get; set; }

        public Guid InvoiceId { get; set; }

        public string Comments { get; set; }

        public string CommentedBy { get; set; }

        public DateTime CommentDate { get; set; }

        public int UserType { get; set; }

        public bool IsCommentFromAdminPanel { get; set; }

        public string BillComId { get; set; }
    }
}
