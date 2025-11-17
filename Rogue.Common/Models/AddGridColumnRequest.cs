using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class AddGridColumnRequest
    {
        public string GridName { get; set; }
        public List<GridColumn> ColumnList { get; set; }
        public List<GridColumn> AllColumns { get; set; }
        public string SortColumn { get; set; }
        public string SortDirection { get; set; }
    }
}
