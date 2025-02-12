namespace Rogue.Web.Models
{
    public class SesstionModelViewModel
    {
        public int SesstionType { get; set; }
        public long SessionExpirationTime { get; set; }
        public long CurrentTime { get; set; }
    }
}
