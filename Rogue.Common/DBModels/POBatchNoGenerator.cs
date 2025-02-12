using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class POBatchNoGenerator
    {
        [Key]
        public int Id { get; set; }

        public string BatchNo { get; set; }
    }
}
