using System;

namespace Rogue.Common.Models
{
    public class PurchaseOrderInvoiceCommentsViewModel
    {
        public Guid Id { get; set; }

        public Guid InvoiceId { get; set; }

        public string Comments { get; set; }

        public string CommentedBy { get; set; }

        public DateTime CommentDate { get; set; }

        public bool IsCommentFromAdminPanel { get; set; }

        public string BillComId { get; set; }

        public string CommentDateStr { 
            get  {
               if(!string.IsNullOrEmpty(BillComId))
                    return CommentDate.ToLocalTime().ToString("hh:mm tt MM/dd/yyyy");
               else
                    return CommentDate.ToString("hh:mm tt MM/dd/yyyy");
            } 
        }
    }

    public class AddInvoiceCommentRequestViewModel
    {
        public Guid InvoiceId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public string Comments { get; set; }

        public int UserType { get; set; }
    }

}
