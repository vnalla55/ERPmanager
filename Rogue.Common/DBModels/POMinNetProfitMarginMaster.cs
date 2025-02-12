using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class POMinNetProfitMarginMaster
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal POProfitMargin { get; set; }
    }
}
