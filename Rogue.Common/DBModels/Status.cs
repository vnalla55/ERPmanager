using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class Status
    {
        [Key]
        public int StatusID { get; set; }

        public string Description { get; set; }
    }
}
