using System;

namespace Rogue.Common.Models
{
    public class UserThirdPartyCredentialViewModel
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string SoftwareName { get; set; }

        public string SoftwareLocation { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string AccessLevel { get; set; }
    }
}
