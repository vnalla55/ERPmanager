using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BillableViewModel : BaseViewModel
    {
        public long BillableId { get; set; }

        public string BillableName { get; set; }
    }

    public class BillableViewModelData
    {
        public List<BillableViewModel> Data { get; set; }
        public int Total { get; set; }

    }

}
