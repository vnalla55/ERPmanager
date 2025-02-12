using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class YardLocationViewModel : BaseViewModel
    {
        public Guid YardLocationId { get; set; }

        public string YardLocationName { get; set; }

        public string Note { get; set; }
    }

    public class YardLocationViewModelData
    {
        public List<YardLocationViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
