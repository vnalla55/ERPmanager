using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class Integration
    {
        public Guid Id { get; set; }

        public int IntegrationsTypeId { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string LicenseNumber { get; set; }

        public string Apitoken { get; set; }

        public bool? IsSandBoxMode { get; set; }

        public int IsDeleted { get; set; }

    }

}
