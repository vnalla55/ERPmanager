using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class ItemCodeMapping
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ItemId { get; set; }

        public Guid ItemCodeId { get; set; }

    }
}
