using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class UserLoginHistory
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime Timestamp { get; set; }

        public string Email { get; set; }

        public bool IsAuthenticationSuceessful { get; set; }

        public string IPAddress { get; set; }
    }
}
