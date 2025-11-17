using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class AssetPhotos
    {
        [Key]
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }

        public string FileName { get; set; }

        public string DisplayName { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

    }
}
