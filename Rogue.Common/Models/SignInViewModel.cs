using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class SignInViewModel
    {
        [Required(ErrorMessage = "Emaild is required")]
        public string EmailId { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
        public bool IsRemember { get; set; }
        public string IPAddress { get; set; }

        [HiddenInput(DisplayValue = false)]
        public string ReturnUrl { get; set; }

    }
}
