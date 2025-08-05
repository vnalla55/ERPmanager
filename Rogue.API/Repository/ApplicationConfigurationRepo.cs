using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.API.Helpers;
using Rogue.Common.DBModels;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.IO;
using System.Linq;
using System.Net;

namespace Rogue.API.Repository
{
    public interface IApplicationConfigurationRepo
    {
        /// <summary>
        /// Insert or update Application Configuration
        /// </summary>
        /// <param name="request"><see cref="ApplicationConfigurationViewModel"/>The ApplicationConfiguration model.</param>
        /// <returns></returns>
        ApiResponseModel SaveApplicationConfiguration(ApplicationConfigurationViewModel request);

        /// <summary>
        /// Reset Application Configuration
        /// </summary>
        /// <returns></returns>
        ApiResponseModel Reset(int Id);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="ApplicationConfigurationViewModel"/> object.
        /// </returns>
        ApplicationConfigurationViewModel Add();

    }

    public class ApplicationConfigurationRepo : IApplicationConfigurationRepo
    {
        private readonly ILogger<ApplicationConfigurationRepo> _logger;
        public RogueDbContext db;
        public IHostEnvironment _hostingEnvironment;
        public readonly IConfiguration _configuration;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public ApplicationConfigurationRepo(ILogger<ApplicationConfigurationRepo> logger, RogueDbContext _db, IConfiguration configuration, IHostEnvironment hostingEnvironment, TenantDbContextFactory tenantDbContextFactory)
        {
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
            _tenantDbContextFactory = tenantDbContextFactory;
        }

        public ApiResponseModel SaveApplicationConfiguration(ApplicationConfigurationViewModel request)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                ApplicationConfiguration ApplicationConfiguration;
                string ApplicationConfigurationPhotoFullUrl = "";
                if (request.Id > 0)//Update
                {
                    ApplicationConfiguration = db.ApplicationConfiguration.FirstOrDefault(p => p.Id == request.Id);

                    if (request.ImageBase64 != null)
                    {
                        //Remove old Image
                        //doc.DeleteImage(ApplicationConfiguration.LogoImageUrl, ImageTypeEnum.ApplicationConfigurationLogo, _hostingEnvironment);
                        //Save new Images

                        //string name = Guid.NewGuid().ToString();
                        var subfolder = "ApplicationConfigurationLogo";
                        var filePath = System.IO.Path.Combine(_hostingEnvironment.ContentRootPath, string.Format("{0}/{1}", "Resources", subfolder));

                        // Delete all images in the folder
                        if (Directory.Exists(filePath))
                        {

                            // Get all files in the folder and delete those with image extensions
                            var imageFiles = Directory.GetFiles(filePath, "*.*", SearchOption.TopDirectoryOnly);

                            // Loop through and delete each image file
                            foreach (var file in imageFiles)
                            {
                                System.IO.File.Delete(file);
                            }

                        }

                        string name = "ApplicationConfigurationLogoImage";

                        //string fileExtention = System.IO.Path.GetExtension(request.DisplayName);
                        string savedImageName = doc.SaveImage(request.ImageBase64, ImageTypeEnum.ApplicationconfigurationLogo, name, _hostingEnvironment, ImageSendType.Base64);
                        ApplicationConfiguration.LogoUrl = savedImageName;
                        ApplicationConfigurationPhotoFullUrl = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(ApplicationConfiguration.LogoUrl, ImageTypeEnum.ApplicationconfigurationLogo);
                    }
                    else
                    {
                        ApplicationConfiguration.LogoUrl = null;
                        ApplicationConfigurationPhotoFullUrl = ApplicationConfiguration.LogoUrl == null ? "/images/NoImage103x52.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(ApplicationConfiguration.LogoUrl, ImageTypeEnum.ApplicationconfigurationLogo);
                    }

                    ApplicationConfiguration.HeaderColor = request.HeaderColor;
                    ApplicationConfiguration.HeaderIconColor = request.HeaderIconColor;
                    ApplicationConfiguration.PrimaryButtonColor = request.PrimaryButtonColor;
                    ApplicationConfiguration.ButtonFontColor = request.ButtonFontColor;
                    ApplicationConfiguration.MenuLinkColor = request.MenuLinkColor;
                    ApplicationConfiguration.MenuFontColor = request.MenuFontColor;
                    ApplicationConfiguration.MenuButtonColor = request.MenuButtonColor;
                    ApplicationConfiguration.SideMenuBackgroundColor = request.SideMenuBackgroundColor;
                    ApplicationConfiguration.NavigationLink = request.NavigationLink;
                    ApplicationConfiguration.PrimaryButtonHover = request.PrimaryButtonHover;
                    ApplicationConfiguration.ActionIconGrid = request.ActionIconGrid;
                    db.SaveChanges();
                }

                response.Message = $"Application Configuration {CommonString.SaveMsg}";
                //response.Data = request.ApplicationConfigurationId;

                AppConfigThemeColorModel actcm = new AppConfigThemeColorModel();

                actcm.HeaderColor = request.HeaderColor;
                actcm.HeaderIconColor = request.HeaderIconColor;
                actcm.MenuLinkColor = request.MenuLinkColor;
                actcm.MenuButtonColor = request.MenuLinkColor;
                actcm.MenuFontColor = request.MenuFontColor;
                actcm.ButtonFontColor = request.ButtonFontColor;
                actcm.NavigationLink = request.NavigationLink;
                actcm.ActionIconGrid = request.ActionIconGrid;
                actcm.MenuButtonColor = request.MenuButtonColor;
                actcm.PrimaryButtonColor = request.PrimaryButtonColor;
                actcm.PrimaryButtonHover = request.PrimaryButtonHover;
                actcm.AppConfigLogo = ApplicationConfigurationPhotoFullUrl;
                actcm.SideMenuBackgroundColor = request.SideMenuBackgroundColor;

                response.Data = actcm;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ApplicationConfigurationRepo SaveApplicationConfiguration - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Application Configuration {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApiResponseModel Reset(int Id)
        {
            using var db = _tenantDbContextFactory.Create();
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                ApplicationConfiguration ApplicationConfiguration;
                string ApplicationConfigurationPhotoFullUrl = "";

                ApplicationConfiguration = db.ApplicationConfiguration.FirstOrDefault(p => p.Id == Id);


                ApplicationConfiguration.HeaderColor = DefaultThemeColor.HeaderColor;
                ApplicationConfiguration.HeaderIconColor = DefaultThemeColor.HeaderIconColor;
                ApplicationConfiguration.PrimaryButtonColor = DefaultThemeColor.PrimaryButtonColor;
                ApplicationConfiguration.ButtonFontColor = DefaultThemeColor.ButtonFontColor;
                ApplicationConfiguration.MenuLinkColor = DefaultThemeColor.MenuLinkColor;
                ApplicationConfiguration.MenuFontColor = DefaultThemeColor.MenuFontColor;
                ApplicationConfiguration.MenuButtonColor = DefaultThemeColor.MenuButtonColor;
                ApplicationConfiguration.SideMenuBackgroundColor = DefaultThemeColor.SideMenuBackgroundColor;
                ApplicationConfiguration.NavigationLink = DefaultThemeColor.NavigationLinkColor;
                ApplicationConfiguration.PrimaryButtonHover = DefaultThemeColor.PrimaryButtonHoverColor;
                ApplicationConfiguration.ActionIconGrid = DefaultThemeColor.ActionIconGridColor;
                db.SaveChanges();

                response.Message = $"Application Configuration {CommonString.SaveMsg}";

                AppConfigThemeColorModel actcm = new AppConfigThemeColorModel();

                actcm.HeaderColor = DefaultThemeColor.HeaderColor;
                actcm.HeaderIconColor = DefaultThemeColor.HeaderIconColor;
                actcm.MenuLinkColor = DefaultThemeColor.MenuLinkColor;
                actcm.MenuButtonColor = DefaultThemeColor.MenuLinkColor;
                actcm.MenuFontColor = DefaultThemeColor.MenuFontColor;
                actcm.ButtonFontColor = DefaultThemeColor.ButtonFontColor;
                actcm.NavigationLink = DefaultThemeColor.NavigationLinkColor;
                actcm.ActionIconGrid = DefaultThemeColor.ActionIconGridColor;
                actcm.MenuButtonColor = DefaultThemeColor.MenuButtonColor;
                actcm.PrimaryButtonColor = DefaultThemeColor.PrimaryButtonColor;
                actcm.PrimaryButtonHover = DefaultThemeColor.PrimaryButtonHoverColor;
                actcm.SideMenuBackgroundColor = DefaultThemeColor.SideMenuBackgroundColor;

                response.Data = actcm;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ApplicationConfigurationRepo SaveApplicationConfiguration - {ex}");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Application Configuration {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public ApplicationConfigurationViewModel Add()
        {
            try
            {
                using var db = _tenantDbContextFactory.Create();
                SaveDoc doc = new SaveDoc();

                ApplicationConfigurationViewModel ApplicationConfigurationViewModel = (from c in db.ApplicationConfiguration
                                                                                       select new ApplicationConfigurationViewModel()
                                                                                       {
                                                                                           Id = c.Id,
                                                                                           HeaderColor = c.HeaderColor,
                                                                                           HeaderIconColor = c.HeaderIconColor,
                                                                                           PrimaryButtonColor = c.PrimaryButtonColor,
                                                                                           ButtonFontColor = c.ButtonFontColor,
                                                                                           MenuLinkColor = c.MenuLinkColor,
                                                                                           MenuFontColor = c.MenuFontColor,
                                                                                           MenuButtonColor = c.MenuButtonColor,
                                                                                           LogoUrl = c.LogoUrl == null ? "/images/NoImage103x52.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(c.LogoUrl, ImageTypeEnum.ApplicationconfigurationLogo),
                                                                                           SideMenuBackgroundColor = c.SideMenuBackgroundColor,
                                                                                           ActionIconGrid = c.ActionIconGrid,
                                                                                           NavigationLink = c.NavigationLink,
                                                                                           PrimaryButtonHover = c.PrimaryButtonHover
                                                                                       }).FirstOrDefault();

                return ApplicationConfigurationViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ApplicationConfigurationRepo Add - {ex}");
                return null;
            }
        }

    }
}
