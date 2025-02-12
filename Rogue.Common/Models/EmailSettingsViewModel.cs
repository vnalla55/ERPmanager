namespace Rogue.Common.Models
{
    public class EmailSettingsViewModel
    {
        public long Id { get; set; }

        public string FromMailAddress { get; set; }

        public string FromMailUsername { get; set; }

        public string FromMailPassword { get; set; }

        public int Port { get; set; }

        public string Host { get; set; }

        public bool EnableSsl { get; set; }


    }
}
