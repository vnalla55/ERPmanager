using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class AssetDocuments
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public string Description { get; set; }

        public Nullable<Guid> DocumentTypeId { get; set; }

        public string FileName { get; set; }

        public string FileExtension { get; set; }

        public string DisplayName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
