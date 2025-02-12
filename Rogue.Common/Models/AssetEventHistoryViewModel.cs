using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AssetEventHistoryViewModel
    {
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public string Event { get; set; }
        public string AssignedToName { get; set; }
        public string AssetLocationName { get; set; }
        public Nullable<DateTime> DueDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public string ActionByName { get; set; }
    }

    public class AssetEventHistoryViewModelData
    {
        public List<AssetEventHistoryViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    #region AssetDetail for Edit Asset Detail List
    public class AssetDetailViewModel
    {
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public string CustomerName { get; set; }
        public string CustomerRepName { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public string BranchLocationName { get; set; }
        public string AssetLocationName { get; set; }
        public string AssignedToName { get; set; }
        public string Notes { get; set; }

    }

    public class AssetDetailViewModelData
    {
        public List<AssetDetailViewModel> Data { get; set; }
        public int Total { get; set; }
    }
    #endregion
}
