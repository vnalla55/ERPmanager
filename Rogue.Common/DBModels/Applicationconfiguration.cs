using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ApplicationConfiguration
    {
        [Key]
        public int Id { get; set; }
        public string LogoUrl { get; set; }
        public string HeaderColor { get; set; }
        public string HeaderIconColor { get; set; }
        public string PrimaryButtonColor { get; set; }
        public string PrimaryButtonHover { get; set; }
        public string ButtonFontColor { get; set; }
        public string MenuLinkColor { get; set; }
        public string SideMenuBackgroundColor { get; set; }
        public string MenuButtonColor { get; set; }
        public string MenuFontColor { get; set; }
        public string NavigationLink { get; set; }
        public string ActionIconGrid { get; set; }

    }
}
