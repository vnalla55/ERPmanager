using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class BundleItemMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid BundleId { get; set; }

        public Nullable<Guid> ItemCodeId { get; set; }
        public Guid ItemId { get; set; }

        public int Qty { get; set; }
    }
}
