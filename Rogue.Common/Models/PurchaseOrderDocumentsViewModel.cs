using Microsoft.AspNetCore.Http;
using System;

namespace Rogue.Common.Models
{
    public class PurchaseOrderDocumentsViewModel
    {
        public long DocumentId { get; set; }

        public Guid PurchaseOrderId { get; set; }

        public string FileName { get; set; }

        public string ImageBase64 { get; set; }

        public string ImageFullPath { get; set; }

        public IFormFile file { get; set; }

    }
}
