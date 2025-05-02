using Microsoft.AspNetCore.Http;
using System;

namespace Rogue.Common.Models
{
    public class JobTicketDocumentsViewModel
    {
        public long DocumentId { get; set; }

        public Guid JobTicketId { get; set; }

        public string FileName { get; set; }

        public string ImageBase64 { get; set; }

        public string ImageFullPath { get; set; }
		public double? Latitude { get; set; }
		public double? Longitude { get; set; }
		public IFormFile file { get; set; }

    }
}
