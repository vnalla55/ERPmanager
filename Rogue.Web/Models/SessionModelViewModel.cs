namespace Rogue.Web.Models
{
    public class SessionModelViewModel
    {
        public int SessionType { get; set; }
        public long SessionExpirationTime { get; set; }
        public long CurrentTime { get; set; }
    }
}
