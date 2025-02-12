using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ApplicationConfigurationViewModel : BaseViewModel
    {
        public int Id { get; set; }
        public string LogoUrl { get; set; }
        public IFormFile logofile { get; set; }
        public string ImageBase64 { get; set; }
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


    public class AppConfigThemeColorModel
    {
        public string AppConfigLogo { get; set; }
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
