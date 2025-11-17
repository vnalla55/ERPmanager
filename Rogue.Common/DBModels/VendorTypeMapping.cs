using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class VendorTypeMapping
    {
        [Key]
        public Guid Id { get; set; }

        public long VendorId { get; set; }

        public long ItemClassId { get; set; }
    }

}
