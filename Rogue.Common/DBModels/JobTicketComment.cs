using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobTicketComment
    {
        [Key]
        public Guid Id { get; set; }

        public Guid JobticketId { get; set; }

        public string Comments { get; set; }

        public string CommentedBy { get; set; }

        public DateTime CommentDate { get; set; }

        public int UserType { get; set; }
    }
}
