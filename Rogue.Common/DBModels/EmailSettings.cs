using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmailSettings
    {
        [Key]
        public long Id { get; set; }

        public string FromMailAddress { get; set; }

        public string FromMailUsername { get; set; }

        public string FromMailPassword { get; set; }

        public int Port { get; set; }

        public string Host { get; set; }

        public bool EnableSsl { get; set; }
    }
}
