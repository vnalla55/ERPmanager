using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class CityMaster
    {
        [Key]
        public long CityId { get; set; }
        public long CountryId { get; set; }
        public long StateId { get; set; }
        public long CountyId { get; set; }
        public string CityName { get; set; }
        public int Status { get; set; }

    }
}
