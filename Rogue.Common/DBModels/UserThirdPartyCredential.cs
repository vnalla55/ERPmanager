using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class UserThirdPartyCredential
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string SoftwareName { get; set; }

        public string SoftwareLocation { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string AccessLevel { get; set; }
    }
}
