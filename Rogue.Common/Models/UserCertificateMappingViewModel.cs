using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class UserCertificateMappingViewModel
    {
        public Guid CertificateMappingId { get; set; }

        public Guid UserId { get; set; }

        public string FileName { get; set; }

        public Nullable<DateTime> ExpirationDate { get; set; }

        public IFormFile CertificateFile { get; set; }

        public string ImageBase64 { get; set; }

        public string ImageFullPath { get; set; }

        public Nullable<Guid> DocumentTypeId { get; set; }

        public string DocumentTypeName { get; set; }

        public string DisplayName { get; set; }

        public Nullable<DateTime> IssueDate { get; set; }

        public Nullable<DateTime> SubmittedDate { get; set; }

        public string strExpirationDate
        {
            get
            {
                return ExpirationDate.HasValue ? ExpirationDate.Value.ToString("MM/dd/yyyy") : string.Empty;
            }
            set
            {
            }
        }


        public string strIssueDate
        {
            get
            {
                return IssueDate.HasValue ? IssueDate.Value.ToString("MM/dd/yyyy") : string.Empty;
            }
            set
            {
            }
        }

        public string strSubmittedDate
        {
            get
            {
                return SubmittedDate.HasValue ? SubmittedDate.Value.ToString("MM/dd/yyyy") : string.Empty;
            }
            set
            {
            }
        }

        public long ExpiringInDays { get; set; }

        public string Comments { get; set; }

        public List<SelectListItem> ListOfDocumentType { get; set; }

        public UserCertificateMappingViewModel()
        {
            ListOfDocumentType = new List<SelectListItem>();
        }

    }
}
