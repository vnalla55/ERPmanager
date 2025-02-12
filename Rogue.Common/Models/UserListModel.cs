using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class UserListModel
    {
        public string SearchText { get; set; }

        public long RoleId { get; set; }

        public List<SelectListItem> listOfRole { get; set; }

        public List<UserModel> UserModels { get; set; }

        //public UserListModel()
        //{
        //    UserModels = new List<UserModel>();
        //}
    }
}
