using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class HolidayMasterViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public int Status { get; set; }
    }

    public class HolidayMasterViewModelData
    {
        public List<HolidayMasterViewModel> Data { get; set; }

        public int Total { get; set; }

    }
}
