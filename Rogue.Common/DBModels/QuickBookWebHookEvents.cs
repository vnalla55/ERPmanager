using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class QuickBookWebHookEvents
    {
        [Key]
        public long Id { get; set; }

        public string QuickBookId { get; set; }

        public string Operation { get; set; }

        public string Name { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? LastUpdateDate { get; set; }

        public bool IsProcessed { get; set; }

    }
}
