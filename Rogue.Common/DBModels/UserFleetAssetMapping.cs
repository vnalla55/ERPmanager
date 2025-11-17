using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class UserFleetAssetMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid AssignAssetId { get; set; }
    }
}
