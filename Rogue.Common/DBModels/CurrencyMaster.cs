using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class CurrencyMaster
    {
        [Key]
        public long Id { get; set; }

        public string Country { get; set; }

        public string CurrencyName { get; set; }

        public string Code { get; set; }

        public string Symbol { get; set; }
    }
}
