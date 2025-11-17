using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class VendorDocumentsMapping
    {
        [Key]
        public Guid DocumentMappingId { get; set; }

        public long VendorId { get; set; }

        public Nullable<Guid> DocumentId { get; set; }

        public string FileName { get; set; }

        public Nullable<DateTime> DateAdded { get; set; }

        public Nullable<DateTime> DateEdited { get; set; }

        public string DisplayName { get; set; }
    }
}
