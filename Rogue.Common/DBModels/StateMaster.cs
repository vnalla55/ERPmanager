using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class StateMaster
    {
        [Key]
        public long StateId { get; set; }

        public string StateName { get; set; }

        public long CountryId { get; set; }

        public int Status { get; set; }

        public string Abbreviation { get; set; }
    }
}
