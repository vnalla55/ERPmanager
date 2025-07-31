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
    public interface ICompanyProfileRepo
    {
        /// <summary>
        /// Insert or update company profile
        /// </summary>
        /// <param name="request"><see cref="CompanyViewModel"/>The Company model.</param>
        /// <returns></returns>
        ApiResponseModel SaveCompanyProfile(CompanyViewModel request);

        /// <summary>
        /// Get dropdown list data
        /// </summary>
        /// <returns>
        ///The <see cref="CompanyViewModel"/> object.
        /// </returns>
        CompanyViewModel Add();

    }

    public class CompanyProfileRepo : ICompanyProfileRepo
    {
        private readonly ILogger<CompanyProfileRepo> _logger;
        public RogueDbContext db;
        public IHostEnvironment _hostingEnvironment;
        public readonly IConfiguration _configuration;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public CompanyProfileRepo(ILogger<CompanyProfileRepo> logger, RogueDbContext _db, IConfiguration configuration, IHostEnvironment hostingEnvironment, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);

        }

        public ApiResponseModel SaveCompanyProfile(CompanyViewModel request)
        {
            ApiResponseModel response = new ApiResponseModel();
            try
            {
                SaveDoc doc = new SaveDoc();
                Company company;
                string CompanyPhotoFullUrl = "";
                if (request.CompanyId > 0)//Update
                {
                    company = db.Company.FirstOrDefault(p => p.CompanyId == request.CompanyId);

                    if (request.ImageBase64 != null)
                    {
                        //Remove old Image
                        //doc.DeleteImage(company.LogoImageUrl, ImageTypeEnum.CompanyProfileLogo, _hostingEnvironment);
                        //Save new Images

                        //string name = Guid.NewGuid().ToString();
                        var subfolder = "CompanyProfileLogo";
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

                        string name = "CompanyLogoImage";

                        //string fileExtention = System.IO.Path.GetExtension(request.DisplayName);
                        string savedImageName = doc.SaveImage(request.ImageBase64, ImageTypeEnum.CompanyProfileLogo, name, _hostingEnvironment, ImageSendType.Base64);
                        company.LogoImageUrl = savedImageName;
                        CompanyPhotoFullUrl = _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(company.LogoImageUrl, ImageTypeEnum.CompanyProfileLogo);
                    }
                    else
                    {
                        company.LogoImageUrl = null;
                        CompanyPhotoFullUrl = company.LogoImageUrl == null ? "/images/NoImage103x52.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(company.LogoImageUrl, ImageTypeEnum.CompanyProfileLogo);
                    }

                    company.CompanyName = request.CompanyName;
                    company.Address = request.Address;
                    company.Email = request.Email;
                    company.StateId = request.StateId;
                    company.CityId = request.CityId;
                    company.CountyId = request.CountryId;
                    company.ZipCode = request.ZipCode;
                    company.Website = request.Website;
                    company.PhoneNo = request.PhoneNo;
                    company.Industry = request.Industry;
                    db.SaveChanges();
                }

                response.Message = $"Company Profile {CommonString.SaveMsg}";
                //response.Data = request.CompanyId;
                response.Data = CompanyPhotoFullUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CompanyProfileRepo SaveCompanyProfile - {ex }");
                response.Code = (int)HttpStatusCode.InternalServerError;
                response.Message = $"Company Profile {CommonString.SaveFailedMsg}";
            }
            return response;
        }

        public CompanyViewModel Add()
        {
            try
            {
                SaveDoc doc = new SaveDoc();

                CompanyViewModel companyViewModel = (from c in db.Company
                                                     select new CompanyViewModel()
                                                     {
                                                         CompanyId = c.CompanyId,
                                                         CompanyName = c.CompanyName,
                                                         Address = c.Address,
                                                         Email = c.Email,
                                                         StateId = c.StateId,
                                                         CountryId = c.CountyId,
                                                         CityId = c.CityId,
                                                         ZipCode = c.ZipCode,
                                                         //LogoImageUrl = c.LogoImageUrl == null ? "/images/no-image.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(c.LogoImageUrl, ImageTypeEnum.CompanyProfileLogo),
                                                         LogoImageUrl = c.LogoImageUrl == null ? "/images/NoImage103x52.png" : _configuration.GetSection("BaseAPIURL").Value + "" + doc.GetImageURL(c.LogoImageUrl, ImageTypeEnum.CompanyProfileLogo),
                                                         Website = c.Website,
                                                         Industry = c.Industry,
                                                         PhoneNo = c.PhoneNo
                                                     }).FirstOrDefault();

                if (companyViewModel != null)
                {
                    companyViewModel.ListofStates = (from sm in db.StateMaster
                                                     where sm.Status == (int)StatusEnum.Active
                                                     orderby sm.StateName
                                                     select new SelectListItem()
                                                     {
                                                         Text = sm.StateName,
                                                         Value = sm.StateId.ToString(),
                                                     }).ToList();

                    companyViewModel.ListOfCounty = (from lm in db.CountyMaster
                                                     orderby lm.CountyName
                                                     where lm.StateId == companyViewModel.StateId
                                                     select new SelectListItem
                                                     {
                                                         Text = lm.CountyName,
                                                         Value = lm.CountyId.ToString(),
                                                     }).ToList();
                    companyViewModel.ListOfCity = (from ctm in db.CityMaster
                                                   orderby ctm.CityName
                                                   where ctm.CountyId == companyViewModel.CountryId
                                                   select new SelectListItem
                                                   {
                                                       Text = ctm.CityName,
                                                       Value = ctm.CityId.ToString(),
                                                   }).ToList();
                }

                return companyViewModel;
            }
            catch (Exception ex)
            {
                _logger.LogError($"CompanyProfileRepo Add - {ex}");
                return null;
            }
        }

    }
}
