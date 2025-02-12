using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmailNoticeRecipients
    {
        [Key]
        public long Id { get; set; }
        public string Emails { get; set; }
        public string DisplayName { get; set; }
        public string Action { get; set; }
    }
}
