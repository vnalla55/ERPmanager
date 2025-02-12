using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class UserProfileViewModel : BaseViewModel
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
        public IFormFile logofile { get; set; }
        public string ImageBase64 { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public Nullable<DateTime> DateOfBirth { get; set; }

        public string SocialSecurityNo { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }
        public List<SelectListItem> ListOfState { get; set; }
        public List<SelectListItem> ListOfCounty { get; set; }
        public List<SelectListItem> ListOfCity { get; set; }

        public UserProfileViewModel()
        {

            ListOfState = new List<SelectListItem>();
            ListOfCounty = new List<SelectListItem>();
            ListOfCity = new List<SelectListItem>();

        }
    }
}
