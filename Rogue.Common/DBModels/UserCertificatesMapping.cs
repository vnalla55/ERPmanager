using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class UserCertificatesMapping
    {
        [Key]
        public Guid CertificateMappingId { get; set; }

        public Guid UserId { get; set; }

        public string FileName { get; set; }

        public Nullable<DateTime> ExpirationDate { get; set; }

        public Nullable<Guid> DocumentTypeId { get; set; }

        public Nullable<DateTime> IssueDate { get; set; }

        public string DisplayName { get; set; }

        public Nullable<DateTime> SubmittedDate { get; set; }

        public string Comments { get; set; }
    }
}
