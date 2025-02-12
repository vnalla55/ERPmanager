using System;

namespace Rogue.Common.Models
{
    public class JobTicketCommentsViewModel
    {
        public Guid Id { get; set; }

        public Guid JobTicketId { get; set; }

        public string Comments { get; set; }

        public string CommentedBy { get; set; }

        public DateTime CommentDate { get; set; }

    }
}
