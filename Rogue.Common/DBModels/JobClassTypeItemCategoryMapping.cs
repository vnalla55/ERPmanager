using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobClassTypeItemCategoryMapping
    {
        [Key]
        public long Id { get; set; }

        public Guid JobClassTypeId { get; set; }

        public long ItemCategoryId { get; set; }

    }

}
