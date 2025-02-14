using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class EmployeePerformanceReviewDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Guid PerformanceReviewId { get; set; }

        public Guid CriteriaId { get; set; }

        public int CriteriaValue { get; set; }

    }
}
