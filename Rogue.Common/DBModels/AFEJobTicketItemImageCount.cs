using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Rogue.Common.DBModels
{
    [Table("AFEJobTicketItemImageCount")]
    public class AFEJobTicketItemImageCount
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid AFENumberId { get; set; }

        //public Guid JobTicketId { get; set; }

        public Guid ItemCodeId { get; set; }

        public int ImageCount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}
