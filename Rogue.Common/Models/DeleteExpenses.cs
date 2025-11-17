using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class DeleteExpensies
    {
        [Required(ErrorMessage = "ExpenseId is required.")]
        public List<Guid> ExpenseIds { get; set; }

        public DeleteExpensies()
        {
            ExpenseIds = new List<Guid>();
        }
    }
}
