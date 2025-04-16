using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Rogue.Common.DBModels
{
    [Table("ItemClassJobClassTypeMapping")]
    public class ItemClassJobClassTypeMapping
    {
        public int Id { get; set; }
        public long ItemClassId { get; set; }
        public Guid JobClassTypeId { get; set; }
    }
}
