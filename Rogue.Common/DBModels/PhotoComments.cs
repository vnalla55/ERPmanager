using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class PhotoComments
    {
        [Key]
        public Guid CommentId { get; set; }
        public string CommentHtml { get; set; }
        public string Comment { get; set; }
        public long DocumentId { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
