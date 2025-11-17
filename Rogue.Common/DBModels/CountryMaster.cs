using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class CountryMaster
    {
        [Key]
        public long CountryId { get; set; }

        public string CountryName { get; set; }

        public int Status { get; set; }

    }
}
