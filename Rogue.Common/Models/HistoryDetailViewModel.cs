using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class HistoryDetailViewModel
    {
        public string ColumnName { get; set; }

        public string OldValue { get; set; }

        public string NewValue { get; set; }
    }

    public class HistoryDetailListViewModel
    {
        public List<HistoryDetailViewModel> HistoryDetails { get; set; }

        public HistoryDetailListViewModel()
        {
            HistoryDetails = new List<HistoryDetailViewModel>();
        }
    }
}
