using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EditAssetReservationListViewModel
    {
        public Guid AssignAssetId { get; set; }

        public Guid ReserveAssetId { get; set; }

        public DateTime DateReserved { get; set; }

        public string ReserveTypeName { get; set; }

        public string CustomerName { get; set; }

        public string CustomerRepresentativeName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string BranchLocationName { get; set; }

        public string AssetLocationName { get; set; }

        public string AssignedToName { get; set; }

        public string Notes { get; set; }
    }

    public class EditAssetReservationListViewModelData
    {
        public List<EditAssetReservationListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
