using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class MasterGridViewColumnDynamicViewModel
    {
        public Guid Id { get; set; }

        public Guid? UserId { get; set; }

        public string GridName { get; set; }

        public string ColumnName { get; set; }
        public string DisplayName { get; set; }

        public bool IsVisible { get; set; }
        public int SortOrder { get; set; }
        public string ColumnWidth { get; set; }
        public bool? IsSortApplicable { get; set; }
        public int SortDirection { get; set; }
    }
}
