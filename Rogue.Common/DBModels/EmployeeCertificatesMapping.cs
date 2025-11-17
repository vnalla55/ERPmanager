using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeeCertificatesMapping
    {
        [Key]
        public Guid CertificateMappingId { get; set; }

        public Guid EmployeeId { get; set; }

        public string FileName { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public Guid? DocumentTypeId { get; set; }

        public string DisplayName { get; set; }

        public DateTime? IssueDate { get; set; }

        public DateTime? SubmittedDate { get; set; }

        public string Comments { get; set; }

    }
}
