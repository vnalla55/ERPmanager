using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.Models
{
    public class DeleteItems
    {
        [Required(ErrorMessage = "ItemIds is required.")]
        public List<Guid> ItemIds { get; set; }

        public DeleteItems()
        {
            ItemIds = new List<Guid>();
        }
    }
}
