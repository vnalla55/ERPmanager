using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class AssetEventAndStatus
    {
        [Key]
        public int ID { get; set; }

        public string Event { get; set; }

        public string Status { get; set; }

        public string EventName { get; set; }
    }
}
