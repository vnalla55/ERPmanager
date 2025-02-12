using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class DocumentLocationViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public string DocumentLocationName { get; set; }
    }

    public class DocumentLocationViewModelData
    {
        public List<DocumentLocationViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
