using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class MasterGridViewColumnDynamic
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? UserId { get; set; }

        public string GridName { get; set; }

        public string ColumnName { get; set; }

        public bool IsVisible { get; set; }

        public string DisplayName { get; set; }
        public int SortOrder { get; set; }
        public string ColumnWidth { get; set; }
        public bool? IsSortApplicable { get; set; }
        public int SortDirection { get; set; }
    }
}
