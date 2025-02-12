using Microsoft.AspNetCore.Http;
using System;

namespace Rogue.Common.Models
{
    public class VendorDocumentsMappingViewModel
    {
        public Guid DocumentMappingId { get; set; }

        public long VendorId { get; set; }

        public string DocumentTypeName { get; set; }

        public string FileName { get; set; }

        public Nullable<Guid> DocumentId { get; set; }

        public Nullable<DateTime> DateAdded { get; set; }

        public Nullable<DateTime> DateEdited { get; set; }

        public string StrDateAdded
        {
            get
            {
                if (DateAdded != null)
                    return DateAdded.Value.ToString("MM-dd-yyyy");
                else
                    return string.Empty;
            }
        }

        public string StrDateEdited
        {
            get
            {
                if (DateEdited != null)
                    return DateEdited.Value.ToString("MM-dd-yyyy");
                else
                    return string.Empty;
            }
        }

        public IFormFile DocumentFile { get; set; }

        public string ImageBase64 { get; set; }

        public string ImageFullPath { get; set; }

        public bool IsRequired { get; set; }

        public string DisplayName { get; set; }
    }
}
