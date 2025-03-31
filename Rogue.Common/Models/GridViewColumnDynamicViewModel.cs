using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class GridViewColumnDynamicViewModel
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string GridName { get; set; }

        public string ColumnName { get; set; }
        public string DisplayName { get; set; }

        public bool IsVisible { get; set; }
        public int SortOrder { get; set; }
        public string ColumnWidth { get; set; }
        public bool? IsSortApplicable { get; set; }
        public int SortDirection { get; set; }

    }

    public class AddGirdColumn
    {
        public string GridName { get; set; }
        public List<GridColumn> GridColumn { get; set; }

        public AddGirdColumn()
        {
            GridColumn = new List<GridColumn>();
        }
    }

    public class GridColumn
    {
        public string ColumnName { get; set; }
        public string DisplayName { get; set; }
        public bool IsVisible { get; set; }
        public int SortOrder { get; set; }
        public string ColumnWidth { get; set; }
    }
}
