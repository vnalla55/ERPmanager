using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class JobTicketCategoryViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedByName { get; set; }

        // Optional: for permission-based UI logic
        //public Guid CreatedBy { get; set; }

        // Optional: to track updates
        //public DateTime? UpdatedDate { get; set; }

        //public string UpdatedByName { get; set; }

        // Optional status or hierarchy fields if needed later
        public int Status { get; set; }
    }

    public class JobTicketCategoryViewModelData
    {
        public List<JobTicketCategoryViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
