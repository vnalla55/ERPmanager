using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class CountyMaster
    {
        [Key]
        public long CountyId { get; set; }
        public long CountryId { get; set; }
        public long StateId { get; set; }

        public string CountyName { get; set; }

        public int Status { get; set; }
    }
}
