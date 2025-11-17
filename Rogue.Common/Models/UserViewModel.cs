using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class UserViewModel : BaseViewModel
    {
        public Guid ID { get; set; }

        public string strid
        {
            get
            {
                if (ID != null)
                    return ID.ToString();
                else
                    return string.Empty;
            }
        }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string UserName { get; set; }
        public string ProfilePhoto { get; set; }
        public string EmailId { get; set; }

        public string PhoneNumber { get; set; }

        public string Password { get; set; }
        public bool IsEnable { get; set; }
        public List<string> userRoles { get; set; }
        public List<SelectListItem> Roles { get; set; }
        public List<UserThirdPartyCredentialViewModel> UserThirdPartyCredentials { get; set; }
        public List<UserRoleMappingViewModel> UserRoleMappings { get; set; }
        public UserViewModel()
        {
            Roles = new List<SelectListItem>();
            UserThirdPartyCredentials = new List<UserThirdPartyCredentialViewModel>();
            UserRoleMappings = new List<UserRoleMappingViewModel>();
        }
    }
}
