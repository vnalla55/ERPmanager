using System;

namespace Rogue.Common.Models
{
    public class UserAssetMappingViewModel
    {
        public Guid AssetMappingId { get; set; }

        public Guid UserId { get; set; }

        public long AssetId { get; set; }
    }
}
