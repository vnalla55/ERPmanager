using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class PerformanceReviewCriteriaViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }
    }

    public class PerformanceReviewCriteriaViewModelData
    {
        public List<PerformanceReviewCriteriaViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
