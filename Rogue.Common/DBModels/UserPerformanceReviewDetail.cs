using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class UserPerformanceReviewDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Guid PerformanceReviewId { get; set; }

        public Guid CriteriaId { get; set; }

        public int CriteriaValue { get; set; }
    }
}
