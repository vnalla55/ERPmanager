using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class HolidayMaster
    {
        [Key]
        public long Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public int Status { get; set; }
    }
}
