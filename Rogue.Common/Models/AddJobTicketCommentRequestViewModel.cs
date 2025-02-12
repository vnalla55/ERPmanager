using System;

namespace Rogue.Common.Models
{
    public class AddJobTicketCommentRequestViewModel
    {
        public Guid JobTicketId { get; set; }

        public string Comments { get; set; }

        public int UserType { get; set; }
    }

}
