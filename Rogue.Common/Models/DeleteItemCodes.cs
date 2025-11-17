using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class DeleteItemCodes
    {
        [Required(ErrorMessage = "ItemCodeId is required.")]
        public List<Guid> ItemCodeIds { get; set; }

        public DeleteItemCodes()
        {
            ItemCodeIds = new List<Guid>();
        }
    }
}
